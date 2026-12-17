using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Aster.Desktop.Services;

public sealed class ScreenCaptureService
{
    private const int MaxCaptureWidth = 1920;
    private const int MaxCaptureHeight = 1080;
    private const int MaxPngBytes = 8 * 1024 * 1024;

    [DllImport("user32.dll")]
    private static extern int GetSystemMetrics(int index);

    public (int Width, int Height) GetPrimaryScreenSize() => (GetSystemMetrics(0), GetSystemMetrics(1));

    public Task<byte[]> CapturePrimaryScreenAsync(CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        var size = GetPrimaryScreenSize();
        int width = size.Width;
        int height = size.Height;
        if (width <= 0 || height <= 0) throw new InvalidOperationException("Unable to read screen dimensions.");

        using var source = new Bitmap(width, height);
        using (var graphics = Graphics.FromImage(source))
            graphics.CopyFromScreen(0, 0, 0, 0, source.Size, CopyPixelOperation.SourceCopy);

        token.ThrowIfCancellationRequested();
        var scale = Math.Min(1d, Math.Min((double)MaxCaptureWidth / width, (double)MaxCaptureHeight / height));
        var outputWidth = Math.Max(1, (int)Math.Round(width * scale));
        var outputHeight = Math.Max(1, (int)Math.Round(height * scale));

        using var capture = new Bitmap(outputWidth, outputHeight);
        using (var graphics = Graphics.FromImage(capture))
        {
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            graphics.CompositingQuality = CompositingQuality.HighQuality;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.DrawImage(source, 0, 0, outputWidth, outputHeight);
        }

        using var output = new MemoryStream();
        capture.Save(output, ImageFormat.Png);
        token.ThrowIfCancellationRequested();
        if (output.Length > MaxPngBytes)
            throw new InvalidOperationException("The screen image is too large to send safely. Reduce display resolution or close visually busy windows and try again.");
        return Task.FromResult(output.ToArray());
    }
}
