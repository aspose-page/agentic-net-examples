// Title: Convert a BMP image to EPS by loading from a file path
// Description: Convert a BMP image to EPS by loading from a file path and saving to a memory stream.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string bmpPath = "input.bmp";
        if (!File.Exists(bmpPath))
        {
            byte[] bmpBytes = new byte[]
            {
                0x42,0x4D, // BM
                0x3A,0x00,0x00,0x00, // file size 58
                0x00,0x00,
                0x00,0x00,
                0x36,0x00,0x00,0x00, // offset to pixel data 54
                // BITMAPINFOHEADER
                0x28,0x00,0x00,0x00, // header size 40
                0x01,0x00,0x00,0x00, // width 1
                0x01,0x00,0x00,0x00, // height 1
                0x01,0x00, // planes 1
                0x18,0x00, // bits per pixel 24
                0x00,0x00,0x00,0x00, // compression (none)
                0x04,0x00,0x00,0x00, // image size 4
                0x13,0x0B,0x00,0x00, // X pixels per meter
                0x13,0x0B,0x00,0x00, // Y pixels per meter
                0x00,0x00,0x00,0x00, // colors used
                0x00,0x00,0x00,0x00, // important colors
                // pixel data (B,G,R) white + padding
                0xFF,0xFF,0xFF,
                0x00
            };
            File.WriteAllBytes(bmpPath, bmpBytes);
        }

        string epsPath = "output.eps";
        try
        {
            using (FileStream bmpStream = new FileStream(bmpPath, FileMode.Open, FileAccess.Read))
            using (MemoryStream epsStream = new MemoryStream())
            {
                PsDocument.SaveImageAsEps(bmpStream, epsStream, new PsSaveOptions());
                File.WriteAllBytes(epsPath, epsStream.ToArray());
                Console.WriteLine($"Saved EPS to memory stream ({epsStream.Length} bytes) and file {epsPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
