// Title: Wrap a BMP image in a PsDocument canvas
// Description: Wrap a BMP image in a PsDocument canvas and generate an EPS file preserving original size.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp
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
        int width = 200;
        int height = 100;
        string bmpPath = "image.bmp";
        string epsPath = "output.eps";

        CreateBmp(bmpPath, width, height);

        var options = new PsSaveOptions();
        options.PageSize = new Size(width, height);

        PsDocument.SaveImageAsEps(bmpPath, epsPath, options);

        Console.WriteLine($"Saved {epsPath}");
    }

    static void CreateBmp(string path, int width, int height)
    {
        using (var fs = new FileStream(path, FileMode.Create, FileAccess.Write))
        {
            int rowSize = ((24 * width + 31) / 32) * 4;
            int pixelArraySize = rowSize * height;
            int fileSize = 14 + 40 + pixelArraySize;

            // BITMAPFILEHEADER
            fs.WriteByte((byte)'B');
            fs.WriteByte((byte)'M');
            WriteInt32(fs, fileSize);
            WriteInt16(fs, 0);
            WriteInt16(fs, 0);
            WriteInt32(fs, 14 + 40);

            // BITMAPINFOHEADER
            WriteInt32(fs, 40);               // header size
            WriteInt32(fs, width);
            WriteInt32(fs, height);
            WriteInt16(fs, 1);                // planes
            WriteInt16(fs, 24);               // bits per pixel
            WriteInt32(fs, 0);                // compression (BI_RGB)
            WriteInt32(fs, pixelArraySize);
            WriteInt32(fs, 2835);             // horizontal resolution (72 DPI)
            WriteInt32(fs, 2835);             // vertical resolution (72 DPI)
            WriteInt32(fs, 0);                // colors used
            WriteInt32(fs, 0);                // important colors

            byte[] padding = new byte[rowSize - width * 3];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    // Blue pixel (BGR)
                    fs.WriteByte(0xFF); // Blue
                    fs.WriteByte(0x00); // Green
                    fs.WriteByte(0x00); // Red
                }
                if (padding.Length > 0)
                    fs.Write(padding, 0, padding.Length);
            }
        }
    }

    static void WriteInt16(Stream s, int value)
    {
        s.WriteByte((byte)(value & 0xFF));
        s.WriteByte((byte)((value >> 8) & 0xFF));
    }

    static void WriteInt32(Stream s, int value)
    {
        s.WriteByte((byte)(value & 0xFF));
        s.WriteByte((byte)((value >> 8) & 0xFF));
        s.WriteByte((byte)((value >> 16) & 0xFF));
        s.WriteByte((byte)((value >> 24) & 0xFF));
    }
}
