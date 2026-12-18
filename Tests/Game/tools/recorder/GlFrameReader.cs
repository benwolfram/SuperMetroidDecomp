using System.Runtime.InteropServices;
using Godot;

namespace Game.Tools;

/// <summary>
/// Reads a viewport's frames back from the graphics card without waiting for it (#4110), by OpenGL itself. Godot's own
/// read (<c>Texture2D.GetImage</c>, 4.7.2 <c>TextureStorage::texture_2d_get</c>) asks for the texture with no buffer to
/// read into, which waits until the card has drawn the whole frame, and has the driver change every pixel to a byte a
/// colour on the processor, 6.6 ms a frame on the RTX 3090. Here each frame is read from a framebuffer of its own, the
/// viewport's texture attached to it, into a buffer of a ring, as Godot keeps its pixels (an opaque viewport is drawn in
/// <c>GL_RGB10_A2</c>: ten bits of red, green and blue and two of alpha in each four bytes, red the lowest), which the
/// card copies as they are while the next frames are drawn (<c>glReadPixels</c>, which returns at once). The buffers lie
/// in the processor's own memory, each mapped for as long as the reader lasts; a frame is given out
/// <see cref="Lag"/> frames after it was drawn, as where it lies, for whoever takes it to read straight from there (the
/// recording's writer, on a thread of its own) and give back (<see cref="Release"/>) once done.
/// </summary>
/// <remarks>
/// Only for Godot drawing with native OpenGL (its <c>opengl3</c> driver on Windows): it calls OpenGL in the context Godot
/// draws in, which is current on the thread a frame is drawn on, and puts back every binding it changes. Frames come
/// out in the order they were drawn; <see cref="Finish"/> gives the last.
/// </remarks>
public sealed class GlFrameReader
{
    /// <summary>How many frames after it was drawn a frame is given out: by then the card has long copied it.</summary>
    public const int Lag = 3;

    /// <summary>The buffers of the ring: enough for the frames being copied and those the writer has yet to take.</summary>
    public const int Buffers = 12;

    private const int GlTexture2D = 0x0DE1, GlRgba = 0x1908, GlUnsignedInt2101010Rev = 0x8368, GlPixelPackBuffer = 0x88EB,
        GlMapReadBit = 0x0001, GlMapPersistentBit = 0x0040, GlMapCoherentBit = 0x0080, GlClientStorageBit = 0x0200,
        GlPackAlignment = 0x0D05, GlTextureBinding2D = 0x8069, GlActiveTexture = 0x84E0, GlTexture0 = 0x84C0,
        GlPixelPackBufferBinding = 0x88ED, GlTextureWidth = 0x1000, GlTextureHeight = 0x1001, GlTextureInternalFormat = 0x1003,
        GlRgb10A2 = 0x8059, GlReadFramebuffer = 0x8CA8, GlReadFramebufferBinding = 0x8CAA, GlColorAttachment0 = 0x8CE0,
        GlFramebufferComplete = 0x8CD5, GlSyncGpuCommandsComplete = 0x9117, GlAlreadySignaled = 0x911A,
        GlConditionSatisfied = 0x911C;

    private readonly Viewport _viewport;
    private readonly Vector2I _size;
    private readonly int _bytes;
    private readonly uint[] _buffers = new uint[Buffers];
    private readonly nint[] _mapped = new nint[Buffers];
    private readonly nint[] _fences = new nint[Buffers];
    private readonly System.Threading.SemaphoreSlim[] _free = new System.Threading.SemaphoreSlim[Buffers];
    private readonly Queue<int> _copying = new();
    private readonly uint[] _framebuffer = new uint[1];
    private int _attached;
    private int _next;

    private readonly GlBindTexture _bindTexture;
    private readonly GlActiveTextureCall _activeTexture;
    private readonly GlGetIntegerv _getIntegerv;
    private readonly GlGetTexLevelParameteriv _getTexLevelParameteriv;
    private readonly GlPixelStorei _pixelStorei;
    private readonly GlGenFramebuffers _genFramebuffers;
    private readonly GlBindFramebuffer _bindFramebuffer;
    private readonly GlFramebufferTexture2D _framebufferTexture2D;
    private readonly GlCheckFramebufferStatus _checkFramebufferStatus;
    private readonly GlReadBufferCall _readBuffer;
    private readonly GlReadPixels _readPixels;
    private readonly GlGenBuffers _genBuffers;
    private readonly GlBindBuffer _bindBuffer;
    private readonly GlBufferStorage _bufferStorage;
    private readonly GlMapBufferRange _mapBufferRange;
    private readonly GlFenceSync _fenceSync;
    private readonly GlClientWaitSync _clientWaitSync;
    private readonly GlDeleteSync _deleteSync;
    private readonly GlFinish _finish;

    /// <summary>Time spent asking for each copy, and waiting for a buffer the writer had not yet given back.</summary>
    public System.Diagnostics.Stopwatch Asking { get; } = new();

    /// <summary>Time spent waiting for the card to finish copying a frame due to be given out.</summary>
    public System.Diagnostics.Stopwatch Waiting { get; } = new();

    /// <summary>A reader of the frames <paramref name="viewport"/> draws, each <paramref name="size"/>.</summary>
    /// <exception cref="InvalidOperationException">Godot is not drawing with native OpenGL.</exception>
    public GlFrameReader(Viewport viewport, Vector2I size)
    {
        ArgumentNullException.ThrowIfNull(viewport);
        string driver = RenderingServer.GetCurrentRenderingDriverName();
        if (driver != "opengl3")
            throw new InvalidOperationException($"Frames are read back by OpenGL itself, and Godot is drawing with \"{driver}\": run it with --rendering-driver opengl3.");
        _viewport = viewport;
        _size = size;
        _bytes = size.X * size.Y * 4;

        nint library = NativeLibrary.Load("opengl32.dll");
        var lookUp = Marshal.GetDelegateForFunctionPointer<WglGetProcAddress>(NativeLibrary.GetExport(library, "wglGetProcAddress"));
        T Function<T>(string name) where T : Delegate
        {
            // OpenGL 1.1's own functions are the library's; the later ones are the driver's, found through it.
            nint found = NativeLibrary.TryGetExport(library, name, out nint own) ? own : lookUp(name);
            if (found is 0 or 1 or 2 or 3 or -1)
                throw new InvalidOperationException($"OpenGL has no function {name} in the context Godot draws in.");
            return Marshal.GetDelegateForFunctionPointer<T>(found);
        }

        _bindTexture = Function<GlBindTexture>("glBindTexture");
        _activeTexture = Function<GlActiveTextureCall>("glActiveTexture");
        _getIntegerv = Function<GlGetIntegerv>("glGetIntegerv");
        _getTexLevelParameteriv = Function<GlGetTexLevelParameteriv>("glGetTexLevelParameteriv");
        _pixelStorei = Function<GlPixelStorei>("glPixelStorei");
        _genFramebuffers = Function<GlGenFramebuffers>("glGenFramebuffers");
        _bindFramebuffer = Function<GlBindFramebuffer>("glBindFramebuffer");
        _framebufferTexture2D = Function<GlFramebufferTexture2D>("glFramebufferTexture2D");
        _checkFramebufferStatus = Function<GlCheckFramebufferStatus>("glCheckFramebufferStatus");
        _readBuffer = Function<GlReadBufferCall>("glReadBuffer");
        _readPixels = Function<GlReadPixels>("glReadPixels");
        _genBuffers = Function<GlGenBuffers>("glGenBuffers");
        _bindBuffer = Function<GlBindBuffer>("glBindBuffer");
        _bufferStorage = Function<GlBufferStorage>("glBufferStorage");
        _mapBufferRange = Function<GlMapBufferRange>("glMapBufferRange");
        _fenceSync = Function<GlFenceSync>("glFenceSync");
        _clientWaitSync = Function<GlClientWaitSync>("glClientWaitSync");
        _deleteSync = Function<GlDeleteSync>("glDeleteSync");
        _finish = Function<GlFinish>("glFinish");

        _genFramebuffers(1, _framebuffer);
        _genBuffers(Buffers, _buffers);
        int bound = GetInteger(GlPixelPackBufferBinding);
        const int flags = GlMapReadBit | GlMapPersistentBit | GlMapCoherentBit;
        for (int buffer = 0; buffer < Buffers; buffer++)
        {
            _bindBuffer(GlPixelPackBuffer, _buffers[buffer]);
            // In the processor's own memory, mapped for good: a frame is read from it at the memory's speed, by any thread.
            _bufferStorage(GlPixelPackBuffer, _bytes, 0, flags | GlClientStorageBit);
            _mapped[buffer] = _mapBufferRange(GlPixelPackBuffer, 0, _bytes, flags);
            if (_mapped[buffer] == 0)
                throw new InvalidOperationException("OpenGL could not map a buffer to read frames from.");
            _free[buffer] = new System.Threading.SemaphoreSlim(1, 1);
        }

        _bindBuffer(GlPixelPackBuffer, (uint)bound);
    }

    /// <summary>The bytes of a frame.</summary>
    public int FrameBytes => _bytes;

    /// <summary>
    /// Starts copying the frame just drawn into a free buffer of the ring, waiting for one while the writer holds every
    /// buffer; then gives out, as where it lies and its buffer's number, the frame drawn <see cref="Lag"/> frames before,
    /// once there is one. Called once a frame, after it is drawn, on the thread Godot draws on.
    /// </summary>
    public (nint Frame, int Buffer)? Read()
    {
        Asking.Start();
        int buffer = _next;
        _next = (_next + 1) % Buffers;
        _free[buffer].Wait();

        // The render target's own texture: the viewport's texture resource is a stand-in for it, with no handle of its own.
        int texture = (int)RenderingServer.TextureGetNativeHandle(RenderingServer.ViewportGetTexture(_viewport.GetViewportRid()));
        if (texture != _attached)
            Attach(texture);
        int boundFramebuffer = GetInteger(GlReadFramebufferBinding), boundBuffer = GetInteger(GlPixelPackBufferBinding),
            packAlignment = GetInteger(GlPackAlignment);
        _bindFramebuffer(GlReadFramebuffer, _framebuffer[0]);
        _readBuffer(GlColorAttachment0);
        _bindBuffer(GlPixelPackBuffer, _buffers[buffer]);
        _pixelStorei(GlPackAlignment, 1);
        // With a buffer bound to read into, this returns at once: the card copies the frame into it as it can, and the
        // fence after it tells when it has.
        _readPixels(0, 0, _size.X, _size.Y, GlRgba, GlUnsignedInt2101010Rev, 0);
        _fences[buffer] = _fenceSync(GlSyncGpuCommandsComplete, 0);
        _pixelStorei(GlPackAlignment, packAlignment);
        _bindBuffer(GlPixelPackBuffer, (uint)boundBuffer);
        _bindFramebuffer(GlReadFramebuffer, (uint)boundFramebuffer);
        _copying.Enqueue(buffer);
        Asking.Stop();
        return _copying.Count > Lag ? GiveOut() : null;
    }

    /// <summary>Gives out the next frame still being copied, as <see cref="Read"/> does; none once none is left.</summary>
    public (nint Frame, int Buffer)? Finish() => _copying.Count > 0 ? GiveOut() : null;

    /// <summary>Takes back a buffer whoever was given its frame is done with.</summary>
    public void Release(int buffer) => _free[buffer].Release();

    /// <summary>Gives out the oldest frame being copied, once the card has copied it.</summary>
    private (nint Frame, int Buffer) GiveOut()
    {
        int buffer = _copying.Dequeue();
        Waiting.Start();
        int status = _clientWaitSync(_fences[buffer], 0, 0);
        if (status is not (GlAlreadySignaled or GlConditionSatisfied))
        {
            // Not yet copied, though it was asked for frames ago: wait for the card to finish everything asked of it.
            _finish();
        }

        _deleteSync(_fences[buffer]);
        _fences[buffer] = 0;
        Waiting.Stop();
        return (_mapped[buffer], buffer);
    }

    /// <summary>
    /// Attaches <paramref name="texture"/> to its framebuffer, once its size and format are checked: the viewport's
    /// texture, the first time and whenever it is another.
    /// </summary>
    /// <exception cref="InvalidDataException">The texture is not the recording's size, or not kept as the frames are read.</exception>
    private void Attach(int texture)
    {
        int unit = GetInteger(GlActiveTexture);
        _activeTexture(GlTexture0);
        int boundTexture = GetInteger(GlTextureBinding2D);
        _bindTexture(GlTexture2D, (uint)texture);
        var width = new int[1];
        var height = new int[1];
        var format = new int[1];
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureWidth, width);
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureHeight, height);
        _getTexLevelParameteriv(GlTexture2D, 0, GlTextureInternalFormat, format);
        _bindTexture(GlTexture2D, (uint)boundTexture);
        _activeTexture(unit);
        if (width[0] != _size.X || height[0] != _size.Y)
            throw new InvalidDataException($"The window drew a frame of {width[0]} by {height[0]}, not the recording's {_size.X} by {_size.Y}; is the screen too small for it?");
        if (format[0] != GlRgb10A2)
            throw new InvalidDataException($"The window's frames are kept in OpenGL's format 0x{format[0]:X}, not the ten bits a colour (GL_RGB10_A2) they are read as.");

        int boundFramebuffer = GetInteger(GlReadFramebufferBinding);
        _bindFramebuffer(GlReadFramebuffer, _framebuffer[0]);
        _framebufferTexture2D(GlReadFramebuffer, GlColorAttachment0, GlTexture2D, (uint)texture, 0);
        int status = _checkFramebufferStatus(GlReadFramebuffer);
        _bindFramebuffer(GlReadFramebuffer, (uint)boundFramebuffer);
        if (status != GlFramebufferComplete)
            throw new InvalidOperationException($"The viewport's texture cannot be read through a framebuffer (status 0x{status:X}).");
        _attached = texture;
    }

    private int GetInteger(int name)
    {
        var value = new int[1];
        _getIntegerv(name, value);
        return value[0];
    }

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint WglGetProcAddress([MarshalAs(UnmanagedType.LPStr)] string name);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindTexture(int target, uint texture);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlActiveTextureCall(int unit);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGetIntegerv(int name, int[] values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGetTexLevelParameteriv(int target, int level, int name, int[] values);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlPixelStorei(int name, int value);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGenFramebuffers(int count, uint[] framebuffers);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindFramebuffer(int target, uint framebuffer);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlFramebufferTexture2D(int target, int attachment, int textureTarget, uint texture, int level);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate int GlCheckFramebufferStatus(int target);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlReadBufferCall(int mode);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlReadPixels(int x, int y, int width, int height, int format, int type, nint pixels);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlGenBuffers(int count, uint[] buffers);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBindBuffer(int target, uint buffer);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlBufferStorage(int target, nint size, nint data, int flags);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GlMapBufferRange(int target, nint offset, nint length, int access);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate nint GlFenceSync(int condition, int flags);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate int GlClientWaitSync(nint sync, int flags, ulong timeout);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlDeleteSync(nint sync);

    [UnmanagedFunctionPointer(CallingConvention.Winapi)]
    private delegate void GlFinish();
}
