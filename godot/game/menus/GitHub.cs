using System.Threading;
using System.Threading.Tasks;
using Godot;
using HttpClient = Godot.HttpClient;

namespace Game.Menus;

/// <summary>
/// Asks GitHub for what the game reads of it: the project's releases (<see cref="ReleaseCheck"/>), and the mods a
/// repository holds and their files (<see cref="ModRepository"/>, #4860). Each request goes through Godot's own HTTP and TLS, not .NET's: on Android the game is .NET
/// compiled for linux-bionic, whose TLS loads OpenSSL's libssl, which Android gives no app, and it aborts the game where
/// it finds none (#4794). It is worked on as each of the tree's frames is drawn, as Godot's own HTTP requests are, so
/// nothing waits for it. A redirect, as GitHub answers for a repository renamed, is followed to where it points.
/// </summary>
public static class GitHub
{
    /// <summary>GitHub's API.</summary>
    public const string Api = "https://api.github.com";

    /// <summary>The project's own repository: its releases, and its base mods (<see cref="ModRepository"/>).</summary>
    public const string Project = "MrJackSpade/SuperMetroidDecomp";

    /// <summary>What the game says of itself and of the answer it wants.</summary>
    private static readonly string[] Headers = ["User-Agent: SuperMetroidRebirth", "Accept: application/vnd.github+json"];

    /// <summary>
    /// The body of the answer to a GET of <paramref name="url"/>, an <c>https://</c> address, following the redirects it
    /// answers with.
    /// </summary>
    /// <exception cref="GitHubNotFoundException">Nothing is there.</exception>
    /// <exception cref="GitHubUnreachableException">It could not be reached, or gave no answer.</exception>
    /// <exception cref="GitHubException">It answered other than OK, redirected in a circle, or its answer was cut off.</exception>
    public static Task<byte[]> Get(string url, SceneTree frames, CancellationToken cancel = default) => Get(url, frames, static _ => { }, cancel);

    /// <summary>
    /// The body of the answer to a GET of <paramref name="url"/>, as <see cref="Get(string, SceneTree)"/>, telling
    /// <paramref name="received"/> the length of each part of the body as it comes (#4926).
    /// </summary>
    /// <exception cref="GitHubNotFoundException">Nothing is there.</exception>
    /// <exception cref="GitHubUnreachableException">It could not be reached, or gave no answer.</exception>
    /// <exception cref="GitHubException">It answered other than OK, redirected in a circle, or its answer was cut off.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled before it ended.</exception>
    public static async Task<byte[]> Get(string url, SceneTree frames, Action<int> received, CancellationToken cancel = default)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        ArgumentNullException.ThrowIfNull(frames);
        ArgumentNullException.ThrowIfNull(received);
        var asked = new HashSet<string>(StringComparer.Ordinal);
        while (true)
        {
            if (!asked.Add(url))
                throw new GitHubException($"GitHub redirected back to {url}.");
            (int code, string? location, byte[] body) = await Ask(url, frames, received, cancel);
            if (code is (int)HttpClient.ResponseCode.MovedPermanently or (int)HttpClient.ResponseCode.Found
                or (int)HttpClient.ResponseCode.TemporaryRedirect or (int)HttpClient.ResponseCode.PermanentRedirect)
            {
                url = location ?? throw new GitHubException($"{url} redirected with no Location.");
                continue;
            }

            if (code == (int)HttpClient.ResponseCode.NotFound)
                throw new GitHubNotFoundException($"{url} answered {code}.");
            if (code != (int)HttpClient.ResponseCode.Ok)
                throw new GitHubException($"{url} answered {code}.");
            return body;
        }
    }

    /// <summary>One request: the answer's code, where a redirect points, and its body, each part's length told to <paramref name="received"/>.</summary>
    private static async Task<(int Code, string? Location, byte[] Body)> Ask(string url, SceneTree frames, Action<int> received, CancellationToken cancel)
    {
        var address = new Uri(url);
        if (address.Scheme != Uri.UriSchemeHttps)
            throw new GitHubException($"{url} is not an https:// address.");
        using var client = new HttpClient();
        if (client.ConnectToHost($"https://{address.Host}", address.Port, TlsOptions.Client()) is var connecting and not Error.Ok)
            throw new GitHubUnreachableException($"The game could not connect to {address.Host}: {connecting}.");
        while (client.GetStatus() is HttpClient.Status.Resolving or HttpClient.Status.Connecting)
            await NextFrame(client, frames, cancel);
        if (client.GetStatus() != HttpClient.Status.Connected)
            throw new GitHubUnreachableException($"{address.Host} could not be reached: {client.GetStatus()}.");
        Expect(client.Request(HttpClient.Method.Get, address.PathAndQuery, Headers), $"ask {address.Host}");
        while (client.GetStatus() == HttpClient.Status.Requesting)
            await NextFrame(client, frames, cancel);
        if (!client.HasResponse())
            throw new GitHubUnreachableException($"{address.Host} gave no answer: {client.GetStatus()}.");
        int code = client.GetResponseCode();
        string? location = client.GetResponseHeadersAsDictionary() is { } headers
            ? headers.Keys.Select(key => key.AsString()).FirstOrDefault(key => key.Equals("Location", StringComparison.OrdinalIgnoreCase)) is { } name
                ? headers[name].AsString()
                : null
            : null;
        using var body = new MemoryStream();
        while (client.GetStatus() == HttpClient.Status.Body)
        {
            byte[] part = client.ReadResponseBodyChunk();
            if (part.Length == 0)
                await NextFrame(client, frames, cancel);
            else
            {
                body.Write(part);
                received(part.Length);
            }
        }

        if (client.GetStatus() is not (HttpClient.Status.Connected or HttpClient.Status.Disconnected))
            throw new GitHubException($"{address.Host}'s answer was cut off: {client.GetStatus()}.");
        return (code, location, body.ToArray());
    }

    /// <summary>Waits for the tree's next frame, then works <paramref name="client"/> on, unless <paramref name="cancel"/> is cancelled by then.</summary>
    /// <exception cref="GitHubException">The connection failed.</exception>
    /// <exception cref="OperationCanceledException">It is cancelled: the connection is closed as the client goes.</exception>
    private static async Task NextFrame(HttpClient client, SceneTree frames, CancellationToken cancel)
    {
        await client.ToSignal(frames, SceneTree.SignalName.ProcessFrame);
        cancel.ThrowIfCancellationRequested();
        Expect(client.Poll(), "hear from GitHub");
    }

    /// <summary>Throws where Godot says <paramref name="doing"/> failed.</summary>
    /// <exception cref="GitHubException"><paramref name="error"/> is a failure.</exception>
    private static void Expect(Error error, string doing)
    {
        if (error != Error.Ok)
            throw new GitHubException($"The game could not {doing}: {error}.");
    }
}

/// <summary>GitHub was asked for something and did not give it.</summary>
public class GitHubException(string message) : IOException(message);

/// <summary>GitHub answered that nothing is at an address: a repository that moved without a redirect, or is gone.</summary>
public sealed class GitHubNotFoundException(string message) : GitHubException(message);

/// <summary>GitHub could not be reached, or gave no answer: as where the device has no connection.</summary>
public sealed class GitHubUnreachableException(string message) : GitHubException(message);
