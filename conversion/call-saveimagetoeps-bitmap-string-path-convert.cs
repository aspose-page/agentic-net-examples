// Title: Call SaveImageToEps using a Bitmap
// Description: Call SaveImageToEps using a Bitmap and string path to convert a BMP image to EPS.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.bmp";
        string outputPath = "output.eps";

        // Create a minimal 1x1 red BMP image byte array
        byte[] bmpBytes = new byte[]
        {
            0x42,0x4D, // BM signature
            0x3A,0x00,0x00,0x00, // file size = 58 bytes
            0x00,0x00, // reserved1
            0x00,0x00, // reserved2
            0x36,0x00,0x00,0x00, // pixel data offset = 54
            // BITMAPINFOHEADER (40 bytes)
            0x28,0x00,0x00,0x00, // header size = 40
            0x01,0x00,0x00,0x00, // width = 1
            0x01,0x00,0x00,0x00, // height = 1
            0x01,0x00, // planes = 1
            0x18,0x00, // bits per pixel = 24
            0x00,0x00,0x00,0x00, // compression = 0 (BI_RGB)
            0x00,0x00,0x00,0x00, // image size (can be 0 for BI_RGB)
            0x13,0x0B,0x00,0x00, // X pixels per meter (2835)
            0x13,0x0B,0x00,0x00, // Y pixels per meter (2835)
            0x00,0x00,0x00,0x00, // colors used = 0
            0x00,0x00,0x00,0x00, // important colors = 0
            // Pixel data (bottom-up, BGR) + padding to 4-byte boundary
            0x00,0x00,0xFF, // blue=0, green=0, red=255 (red pixel)
            0x00 // padding byte
        };

        // Write the BMP file to disk
        File.WriteAllBytes(inputPath, bmpBytes);

        try
        {
            // Convert the BMP image to EPS using the static overload
            PsDocument.SaveImageAsEps(inputPath, outputPath, new PsSaveOptions());

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
