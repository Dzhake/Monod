using System.Globalization;
using System.Text;
using Utf8Writer = Utf8StringInterpolation.Utf8StringWriter<System.Buffers.ArrayBufferWriter<byte>>;

namespace Monod.Utils.General;

/// <summary>
/// Thread-local, UTF-8 scratch buffer for immediate-mode text.
/// </summary>
public static class Utf8Builder
{
    private const int InitialCapacity = 256;

    // Worst-case content lengths, excluding any NUL:
    // Ms:       '-' + 39 digits + '.' + 4 decimals + " ms"  = 48
    // ByteSize: '-' + 10 digits + '.' + 1 decimal + " GB"   = 16
    private const int MaxMsLength = 56;
    private const int MaxByteSizeLength = 24;

    [ThreadStatic] private static byte[]? _buffer;
    /// <summary>
    /// Size of the current content.
    /// </summary>
    [ThreadStatic] public static int Length;
    /// <summary>
    /// Amount of currently open scopes.
    /// </summary>
    [ThreadStatic] public static int Depth;

    private static byte[] Buffer => _buffer ??= new byte[InitialCapacity];

    /// <summary>
    /// Formats an ms value like "0.5432 ms", NUL-terminated.
    /// </summary>
    public static ReadOnlySpan<byte> Ms(float ms)
    {
        if (Depth == 0) Length = 0;
        int start = Length;
        AppendMs(ms);
        return TakeSegment(start);
    }

    /// <summary>
    /// Formats a byte size like "1.5 KB", NUL-terminated.
    /// </summary>
    public static ReadOnlySpan<byte> ByteSize(long bytes)
    {
        if (Depth == 0) Length = 0;
        int start = Length;
        AppendByteSize(bytes);
        return TakeSegment(start);
    }

    /// <summary>
    /// Formats any value with an optional format string, NUL-terminated.
    /// </summary>
    public static ReadOnlySpan<byte> Format<T>(T value, string? format = null)
    {
        if (Depth == 0) Length = 0;
        int start = Length;
        AppendFormat(value, format);
        return TakeSegment(start);
    }

    /// <summary>
    /// Returns a UTF-8 literal as a NUL-terminated string.
    /// </summary>
    public static ReadOnlySpan<byte> Raw(ReadOnlySpan<byte> utf8)
    {
        if (Depth == 0) Length = 0;
        int start = Length;
        AppendRaw(utf8);
        return TakeSegment(start);
    }

    /// <summary>
    /// Re-encodes a managed string to UTF-8, NUL-terminated.
    /// </summary>
    /// <remarks>
    /// null or empty yields just the terminator (an empty string).
    /// </remarks>
    public static ReadOnlySpan<byte> String(string? s)
    {
        if (Depth == 0) Length = 0;
        int start = Length;
        AppendString(s);
        return TakeSegment(start);
    }

    /// <summary>
    /// Returns the current buffer as one NUL-terminated string.
    /// </summary>
    /// <remarks>
    /// Contains everything written since the current composition began (the outermost open scope, or the last top-level call). The terminator is included in Length.
    /// </remarks>
    public static ReadOnlySpan<byte> GetBuffer() => Buffer.AsSpan(0, Length + 1);

    /// <summary>
    /// Grows the thread's buffer to at least <paramref name="minimumCapacity"/> bytes.
    /// </summary>
    public static byte[] EnsureCapacity(int minimumCapacity) => EnsureCapacity(Buffer, minimumCapacity);

    /// <summary>
    /// Grows the thread's buffer to at least minimum bytes, copying old content.
    /// </summary>
    /// <remarks>
    /// Content and the trailing NUL are copied to the new array. The old array might still be used by some spans.
    /// </remarks>
    private static byte[] EnsureCapacity(byte[] current, int minimum)
    {
        if (minimum <= current.Length) return current;

        int size = Math.Max(minimum, current.Length * 2);
        byte[] grown = GC.AllocateUninitializedArray<byte>(size); // or new byte[size] on older TFMs
        Array.Copy(current, grown, Length + 1);
        return _buffer = grown;
    }

    /// <summary>
    /// Turns the sentinel NUL left by the last core write into the segment's own terminator, then places a fresh sentinel after it.
    /// </summary>
    private static ReadOnlySpan<byte> TakeSegment(int start)
    {
        Length++;
        Buffer[Length] = 0;
        return Buffer.AsSpan(start, Length - start);
    }

    /// <summary>
    /// Appends a UTF-8 literal.
    /// </summary>
    public static void AppendRaw(ReadOnlySpan<byte> utf8)
    {
        byte[] buf = EnsureCapacity(Buffer, Length + utf8.Length + 2); // content + NUL + sentinel
        utf8.CopyTo(buf.AsSpan(Length));
        Length += utf8.Length;
        buf[Length] = 0;
    }

    /// <summary>
    /// Re-encodes a managed string to UTF-8 and appends it.
    /// </summary>
    public static void AppendString(string? s)
    {
        if (string.IsNullOrEmpty(s)) return;

        var utf8 = Encoding.UTF8;
        int needed = utf8.GetByteCount(s);
        byte[] buf = EnsureCapacity(Length + needed + 2); // content + NUL + sentinel
        Length += utf8.GetBytes(s.AsSpan(), buf.AsSpan(Length));
        buf[Length] = 0;
    }

    /// <summary>
    /// Appends an ms value, formatting it like this: "0.5432 ms".
    /// </summary>
    public static void AppendMs(float ms)
    {
        byte[] buf = EnsureCapacity(Buffer, Length + MaxMsLength + 2); // content + NUL + sentinel
        var writer = new Utf8Writer(0, 0, buf.AsSpan(Length), CultureInfo.InvariantCulture);
        writer.AppendFormatted(ms, format: "F4");
        writer.AppendUtf8(" ms"u8);
        Length += writer.GetCurrentWritten();
        buf[Length] = 0;
    }

    /// <summary>
    /// Appends a byte size, formatting it like this: "1.5 KB".
    /// </summary>
    public static void AppendByteSize(long bytes)
    {
        double value = bytes;
        int unit = 0;
        while (unit < 3 && value >= 1024d) { value /= 1024d; unit++; }

        byte[] buf = EnsureCapacity(Buffer, Length + MaxByteSizeLength + 2); // content + NUL + sentinel
        var writer = new Utf8Writer(0, 0, buf.AsSpan(Length), CultureInfo.InvariantCulture);
        writer.AppendFormatted(value, format: "F1");
        writer.AppendUtf8(BytesUnit(unit));
        Length += writer.GetCurrentWritten();
        buf[Length] = 0;
    }

    /// <summary>
    /// Appends any formatted value.
    /// </summary>
    public static void AppendFormat<T>(T value, string? format = null)
    {
        while (true)
        {
            byte[] buf = Buffer;
            var writer = new Utf8Writer(0, 0, buf.AsSpan(Length), CultureInfo.InvariantCulture);
            writer.AppendFormatted(value, format: format);
            int written = writer.GetCurrentWritten();

            // Room for content + its NUL + the sentinel NUL.
            if (written + 2 <= buf.Length - Length)
            {
                Length += written;
                buf[Length] = 0;
                return;
            }

            EnsureCapacity(buf, buf.Length * 2);
        }
    }

    /// <summary>
    /// Returns the unit suffix for a byte-size value.
    /// </summary>
    private static ReadOnlySpan<byte> BytesUnit(int unit)
        => unit switch { 0 => " B"u8, 1 => " KB"u8, 2 => " MB"u8, _ => " GB"u8 };



    /// <summary>
    /// Opens a scope. Useful for constructing a single string from multiple values and for keeping a persistent prefix for different strings (e.g. open a scope, write some "prefix", then open another scope, write the "content", so you get "prefix+content", and then you can use <see cref="Scope.Reset"/> to get the "prefix" back, and then you can append to it again).
    /// </summary>
    /// <remarks>
    /// The outermost Begin (no other scope open) clears the buffer.<br/>
    /// Don't forget to dispose!
    /// </remarks>
    public static Scope Begin()
    {
        if (Depth == 0) Length = 0;
        Depth++;
        return new Scope(Length);
    }

    /// <summary>
    /// A rewind mark into the thread's buffer; opened via Begin, always used with `using`.
    /// </summary>
    /// <remarks>
    /// Fragments (Append*) build one string read via GetBuffer. Segments (Text/Ms/
    /// ByteSize/Format) are separate NUL-terminated strings meant to be held and
    /// displayed side by side; each owns its terminator, so later writes never corrupt
    /// earlier segments.
    /// </remarks>
    public readonly ref struct Scope
    {
        /// <summary>
        /// Index of the scope's start in the buffer.
        /// </summary>
        public readonly int Mark;

        internal Scope(int mark)
        {
            Mark = mark;
        }

        /// <summary>
        /// Rewinds to the scope's start; the scope stays usable, handy inside loops.
        /// </summary>
        /// <remarks>
        /// Content written before the mark (e.g. a prefix by an outer scope) is untouched.
        /// </remarks>
        public void Reset()
        {
            Length = Mark;
            Buffer[Mark] = 0;
        }

        /// <summary>
        /// Rewinds to the scope's start and closes it.
        /// </summary>
        public void Dispose()
        {
            Length = Mark;
            Depth--;
            Buffer[Mark] = 0;
        }

        /// <summary>
        /// Get the buffer starting at this scope's start.
        /// </summary>
        public ReadOnlySpan<byte> GetBuffer() => Buffer.AsSpan(Mark, Length + 1);
    }
}