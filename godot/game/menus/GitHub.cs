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

    /// <summary>
    /// How long, in microseconds of the wall clock, a frame may spend on a download or on hashing one before it waits
    /// for the next frame: a fast download never holds a frame up, nor is it held to a frame's worth of bytes. Menu work,
    /// not play, so the wall clock may measure it.
    /// </summary>
    internal const ulong FrameBudget = 2000;

    /// <summary>The longest a request may hear nothing, in seconds of play, before it is given up as cut off.</summary>
    public const double MostQuiet = 30;

    /// <summary>The most of one frame's wait counted as quiet: a longer one is the game paused (on Android, sent to the background), not GitHub silent.</summary>
    public const double MostOfAFrame = 0.25;

    /// <summary>What the game says of itself and of the answer it wants.</summary>
    private static readonly string[] Headers = ["User-Agent: SuperMetroidRebirth", "Accept: application/vnd.github+json"];

    /// <summary>
    /// The body of the answer to a GET of <paramref name="url"/>, an <c>https://</c> address, following the redirects it
    /// answers with.
    /// </summary>
    /// <exception cref="IOException">It could not be reached, answered other than OK, redirected in a circle, or its answer was cut off.</exception>
    public static Task<byte[]> Get(string url, SceneTree frames) => Get(url, frames, static _ => { });

    /// <summary>The body of the answer to a GET of <paramref name="url"/>, as <see cref="Get(string, SceneTree)"/>, given up where <paramref name="cancel"/> is cancelled.</summary>
    /// <exception cref="IOException">It could not be reached, answered other than OK, redirected in a circle, or its answer was cut off.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled; it is heard at the next frame.</exception>
    public static async Task<byte[]> Get(string url, SceneTree frames, CancellationToken cancel)
    {
        using var body = new MemoryStream();
        await Fetch(url, frames, static _ => { }, body, cancel);
        return body.ToArray();
    }

    /// <summary>
    /// The body of the answer to a GET of <paramref name="url"/>, as <see cref="Get(string, SceneTree)"/>, telling
    /// <paramref name="received"/> the length of each part of the body as it comes (#4926).
    /// </summary>
    /// <exception cref="IOException">It could not be reached, answered other than OK, redirected in a circle, or its answer was cut off.</exception>
    public static async Task<byte[]> Get(string url, SceneTree frames, Action<int> received)
    {
        using var body = new MemoryStream();
        await Fetch(url, frames, received, body, CancellationToken.None);
        return body.ToArray();
    }

    /// <summary>
    /// Writes the body of the answer to a GET of <paramref name="url"/> to the file <paramref name="path"/> as it comes,
    /// as <see cref="Get(string, SceneTree)"/> asks, holding none of it whole: a release's game is too big to (#4586);
    /// the length of each part is told to <paramref name="received"/> as it comes.
    /// What <paramref name="path"/> held is replaced; where the download fails or is cancelled, it is left part written.
    /// </summary>
    /// <exception cref="IOException">It could not be reached, answered other than OK, redirected in a circle, its answer was cut off, or the file could not be written.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled; it is heard at the next frame.</exception>
    public static async Task Download(string url, string path, SceneTree frames, Action<int> received, CancellationToken cancel)
    {
        await using var file = new FileStream(path, FileMode.Create, System.IO.FileAccess.Write);
        await Fetch(url, frames, received, file, cancel);
    }

    /// <summary>Writes the body of the answer to a GET of <paramref name="url"/> to <paramref name="body"/>, following the redirects it answers with.</summary>
    /// <exception cref="IOException">It could not be reached, answered other than OK, redirected in a circle, or its answer was cut off.</exception>
    private static async Task Fetch(string url, SceneTree frames, Action<int> received, Stream body, CancellationToken cancel)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(url);
        ArgumentNullException.ThrowIfNull(frames);
        ArgumentNullException.ThrowIfNull(received);
        var asked = new HashSet<string>(StringComparer.Ordinal);
        while (true)
        {
            if (!asked.Add(url))
                throw new IOException($"GitHub redirected back to {url}.");
            (int code, string? location) = await Ask(url, frames, received, body, cancel);
            if (code is (int)HttpClient.ResponseCode.MovedPermanently or (int)HttpClient.ResponseCode.Found
                or (int)HttpClient.ResponseCode.TemporaryRedirect or (int)HttpClient.ResponseCode.PermanentRedirect)
            {
                url = location ?? throw new IOException($"{url} redirected with no Location.");
                continue;
            }

            if (code != (int)HttpClient.ResponseCode.Ok)
                throw new IOException($"{url} answered {code}.");
            return;
        }
    }

    /// <summary>
    /// One request: the answer's code and where a redirect points. The body of an OK answer is written to
    /// <paramref name="body"/>, each part's length told to <paramref name="received"/>; any other answer's is let go.
    /// </summary>
    private static async Task<(int Code, string? Location)> Ask(string url, SceneTree frames, Action<int> received, Stream body, CancellationToken cancel)
    {
        var address = new Uri(url);
        if (address.Scheme != Uri.UriSchemeHttps)
            throw new IOException($"{url} is not an https:// address.");
        using var client = new HttpClient();
        var quiet = new Quiet(address.Host);
        Expect(client.ConnectToHost($"https://{address.Host}", address.Port, TlsOptions.Client()), $"connect to {address.Host}");
        while (client.GetStatus() is HttpClient.Status.Resolving or HttpClient.Status.Connecting)
            await NextFrame(client, frames, quiet, cancel);
        if (client.GetStatus() != HttpClient.Status.Connected)
            throw new IOException($"{address.Host} could not be reached: {client.GetStatus()}.");
        Expect(client.Request(HttpClient.Method.Get, address.PathAndQuery, Headers), $"ask {address.Host}");
        quiet.Heard();
        while (client.GetStatus() == HttpClient.Status.Requesting)
            await NextFrame(client, frames, quiet, cancel);
        if (!client.HasResponse())
            throw new IOException($"{address.Host} gave no answer: {client.GetStatus()}.");
        quiet.Heard();
        int code = client.GetResponseCode();
        string? location = client.GetResponseHeadersAsDictionary() is { } headers
            ? headers.Keys.Select(key => key.AsString()).FirstOrDefault(key => key.Equals("Location", StringComparison.OrdinalIgnoreCase)) is { } name
                ? headers[name].AsString()
                : null
            : null;
        bool kept = code == (int)HttpClient.ResponseCode.Ok;
        ulong frameFrom = Time.GetTicksUsec();
        while (client.GetStatus() == HttpClient.Status.Body)
        {
            byte[] part = client.ReadResponseBodyChunk();
            if ((part.Length == 0 || Time.GetTicksUsec() - frameFrom >= FrameBudget) && client.GetStatus() == HttpClient.Status.Body)
            {
                // A body that comes faster than it is read is read only for a part of each frame, so play never
                // stalls on it; each frame reads at least one chunk. A body read to its end (one sent without its
                // length ends as the server closes) has nothing left to wait for, and a closed client cannot be polled.
                await NextFrame(client, frames, quiet, cancel);
                frameFrom = Time.GetTicksUsec();
            }

            if (part.Length == 0)
                continue;
            quiet.Heard();
            if (kept)
            {
                body.Write(part);
                received(part.Length);
            }
        }

        if (client.GetStatus() is not (HttpClient.Status.Connected or HttpClient.Status.Disconnected))
            throw new IOException($"{address.Host}'s answer was cut off: {client.GetStatus()}.");
        return (code, location);
    }

    /// <summary>Waits for the tree's next frame, then works <paramref name="client"/> on.</summary>
    /// <exception cref="IOException">The connection failed, or has heard nothing for <see cref="MostQuiet"/> seconds.</exception>
    /// <exception cref="OperationCanceledException"><paramref name="cancel"/> was cancelled.</exception>
    private static async Task NextFrame(HttpClient client, SceneTree frames, Quiet quiet, CancellationToken cancel)
    {
        await client.ToSignal(frames, SceneTree.SignalName.ProcessFrame);
        cancel.ThrowIfCancellationRequested();
        quiet.Waited();
        Expect(client.Poll(), "hear from GitHub");
    }

    /// <summary>
    /// How long, in seconds of play, a request has gone quiet, once another frame's wait of <paramref name="waited"/>
    /// seconds has heard nothing: the quiet before it and that wait, of which no more than <see cref="MostOfAFrame"/>
    /// counts, so that the game paused in the background never gives up a request that comes on as it comes back.
    /// </summary>
    public static double QuietAfter(double quiet, double waited) => quiet + Math.Clamp(waited, 0, MostOfAFrame);

    /// <summary>
    /// A request's quiet (<see cref="QuietAfter"/>): Godot's HTTP waits for ever on a connection that hears nothing more,
    /// as one does whose network went away without a word, so the request is given up after <see cref="MostQuiet"/>.
    /// </summary>
    private sealed class Quiet(string host)
    {
        private ulong _last = Time.GetTicksMsec();
        private double _seconds;

        /// <summary>Something was heard: the quiet begins again.</summary>
        public void Heard() => _seconds = 0;

        /// <summary>A frame was waited, nothing heard.</summary>
        /// <exception cref="IOException">The quiet has gone on longer than <see cref="MostQuiet"/>.</exception>
        public void Waited()
        {
            ulong now = Time.GetTicksMsec();
            _seconds = QuietAfter(_seconds, (now - _last) / 1000.0);
            _last = now;
            if (_seconds > MostQuiet)
                throw new IOException($"{host} has said nothing for {MostQuiet} seconds.");
        }
    }

    /// <summary>Throws where Godot says <paramref name="doing"/> failed.</summary>
    /// <exception cref="IOException"><paramref name="error"/> is a failure.</exception>
    private static void Expect(Error error, string doing)
    {
        if (error != Error.Ok)
            throw new IOException($"The game could not {doing}: {error}.");
    }
}
