// Title: Convert a BMP image to EPS
// Description: Convert a BMP image to EPS, calculating its point dimensions from pixel size and source DPI.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Define source image properties
        int pixelWidth = 200;
        int pixelHeight = 100;
        float sourceDpi = 96f; // DPI of the source image

        // Create a simple BMP file (1x1 red pixel) and then resize it to desired dimensions
        string bmpPath = "input.bmp";
        CreateSimpleBmp(bmpPath, pixelWidth, pixelHeight);

        // Calculate EPS page size in points (1 point = 1/72 inch)
        float widthPoints = pixelWidth * 72f / sourceDpi;
        float heightPoints = pixelHeight * 72f / sourceDpi;
        var pageSize = new Size((int)Math.Round(widthPoints), (int)Math.Round(heightPoints));

        // Prepare save options with calculated page size
        var saveOptions = new PsSaveOptions();
        saveOptions.PageSize = pageSize;

        // Output EPS path
        string epsPath = "output.eps";

        // Convert BMP to EPS
        PsDocument.SaveImageAsEps(bmpPath, epsPath, saveOptions);

        Console.WriteLine($"Saved {epsPath}");
    }

    // Creates a BMP file with the specified pixel dimensions filled with a solid color.
    // Since System.Drawing.Bitmap is prohibited, we generate a minimal BMP header and raw pixel data.
    static void CreateSimpleBmp(string path, int width, int height)
    {
        // BMP header (14 bytes)
        byte[] header = new byte[14];
        header[0] = 0x42; // 'B'
        header[1] = 0x4D; // 'M'

        int rowSize = ((24 * width + 31) / 32) * 4; // each row padded to 4-byte boundary
        int pixelDataSize = rowSize * height;
        int fileSize = 14 + 40 + pixelDataSize;

        // File size
        header[2] = (byte)(fileSize);
        header[3] = (byte)(fileSize >> 8);
        header[4] = (byte)(fileSize >> 16);
        header[5] = (byte)(fileSize >> 24);

        // Reserved fields (0)
        header[6] = header[7] = header[8] = header[9] = 0;

        // Offset to pixel data (14 + 40 = 54)
        int offset = 54;
        header[10] = (byte)(offset);
        header[11] = (byte)(offset >> 8);
        header[12] = (byte)(offset >> 16);
        header[13] = (byte)(offset >> 24);

        // DIB header (BITMAPINFOHEADER, 40 bytes)
        byte[] dib = new byte[40];
        // Header size
        dib[0] = 40; dib[1] = dib[2] = dib[3] = 0;
        // Width
        dib[4] = (byte)(width);
        dib[5] = (byte)(width >> 8);
        dib[6] = (byte)(width >> 16);
        dib[7] = (byte)(width >> 24);
        // Height
        dib[8] = (byte)(height);
        dib[9] = (byte)(height >> 8);
        dib[10] = (byte)(height >> 16);
        dib[11] = (byte)(height >> 24);
        // Planes
        dib[12] = 1; dib[13] = 0;
        // Bits per pixel (24)
        dib[14] = 24; dib[15] = 0;
        // Compression (0 = BI_RGB)
        // Image size (can be 0 for BI_RGB, but we set it)
        dib[20] = (byte)(pixelDataSize);
        dib[21] = (byte)(pixelDataSize >> 8);
        dib[22] = (byte)(pixelDataSize >> 16);
        dib[23] = (byte)(pixelDataSize >> 24);
        // Horizontal resolution (pixels per meter, 72 DPI ≈ 2835)
        int ppm = 2835;
        dib[24] = (byte)(ppm);
        dib[25] = (byte)(ppm >> 8);
        dib[26] = (byte)(ppm >> 16);
        dib[27] = (byte)(ppm >> 24);
        // Vertical resolution
        dib[28] = (byte)(ppm);
        dib[29] = (byte)(ppm >> 8);
        dib[30] = (byte)(ppm >> 16);
        dib[31] = (byte)(ppm >> 24);
        // Colors used (0)
        // Important colors (0)

        // Pixel data: fill with solid red (B=0, G=0, R=255)
        byte[] pixelData = new byte[pixelDataSize];
        for (int y = 0; y < height; y++)
        {
            int rowStart = y * rowSize;
            for (int x = 0; x < width; x++)
            {
                int pixelStart = rowStart + x * 3;
                pixelData[pixelStart] = 0;       // Blue
                pixelData[pixelStart + 1] = 0;   // Green
                pixelData[pixelStart + 2] = 255; // Red
            }
            // Padding bytes are already zero-initialized
        }

        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        {
            fs.Write(header, 0, header.Length);
            fs.Write(dib, 0, dib.Length);
            fs.Write(pixelData, 0, pixelData.Length);
        }
    }
}
