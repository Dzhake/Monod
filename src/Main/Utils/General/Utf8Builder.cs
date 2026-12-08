using System.Globalization;
using Utf8Writer = Utf8StringInterpolation.Utf8StringWriter<System.Buffers.ArrayBufferWriter<byte>>;

namespace Monod.Utils.General;

/// <summary>
/// Thread-local UTF-8 buffer for immediate-mode text. Returned spans are NUL-terminated (terminator included in Length)
/// </summary>
public static class Utf8Builder
{
    private const int InitialCapacity = 32;

    [ThreadStatic]
    private static byte[]? _buffer;

    /// <summary>
    /// Global shared utf-8 buffer.
    /// </summary>
    public static byte[] Buffer => _buffer ??= new byte[InitialCapacity];

    /// <summary>
    /// Format an ms values like this: "0.5432 ms\0".
    /// </summary>
    public static ReadOnlySpan<byte> Ms(float ms, int offset = 0)
    {
        while (true)
        {
            byte[] buffer = Buffer;
            var writer = new Utf8Writer(0, 0, buffer.AsSpan(offset), CultureInfo.InvariantCulture);
            writer.AppendFormatted(ms, format: "F4");
            writer.AppendUtf8(" ms\0"u8);
            int len = writer.GetCurrentWritten();

            if (writer.GetAllocatedDestinationSize() == buffer.Length - offset)
                return buffer.AsSpan(offset, len);

            _buffer = new byte[buffer.Length * 2];
        }
    }

    /// <summary>
    /// Format size (in bytes) value like this: "512.0 B\0", "1.5 KB\0", "12.3 MB\0", "1.2 GB\0".
    /// </summary>
    public static ReadOnlySpan<byte> ByteSize(long bytes, int offset = 0)
    {
        double value = bytes;
        int unit = 0;
        while (unit < 3 && value >= 1024d) { value /= 1024d; unit++; }

        while (true)
        {
            byte[] buffer = Buffer;
            var writer = new Utf8Writer(0, 0, buffer.AsSpan(offset), CultureInfo.InvariantCulture);
            writer.AppendFormatted(value, format: "F1");
            writer.AppendUtf8(BytesUnit(unit));
            writer.AppendUtf8("\0"u8);
            int len = writer.GetCurrentWritten();

            if (writer.GetAllocatedDestinationSize() == buffer.Length - offset)
                return buffer.AsSpan(offset, len);

            _buffer = new byte[buffer.Length * 2];
        }
    }

    private static ReadOnlySpan<byte> BytesUnit(int unit) => unit switch { 0 => " B"u8, 1 => " KB"u8, 2 => " MB"u8, _ => " GB"u8 };

    public static ReadOnlySpan<byte> Format<T>(T value, int offset = 0, string? format = null)
    {
        while (true)
        {
            byte[] buffer = Buffer;
            var writer = new Utf8Writer(0, 0, buffer.AsSpan(offset), CultureInfo.InvariantCulture);
            writer.AppendFormatted(value, format: format);
            writer.AppendUtf8("\0"u8);
            int len = writer.GetCurrentWritten();

            if (writer.GetAllocatedDestinationSize() == buffer.Length - offset)
                return buffer.AsSpan(offset, len);

            _buffer = new byte[buffer.Length * 2];
        }
    }
}
