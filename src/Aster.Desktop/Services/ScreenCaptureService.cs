using System.IO;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

namespace Aster.Desktop.Services;

public sealed class ScreenCaptureService
{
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
        using var bitmap = new Bitmap(width, height);
        using (var graphics = Graphics.FromImage(bitmap))
            graphics.CopyFromScreen(0, 0, 0, 0, bitmap.Size, CopyPixelOperation.SourceCopy);
        using var output = new MemoryStream();
        bitmap.Save(output, ImageFormat.Png);
        return Task.FromResult(output.ToArray());
    }
}
