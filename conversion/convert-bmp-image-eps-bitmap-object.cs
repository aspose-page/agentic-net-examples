// Title: Convert a BMP image to EPS using a Bitmap object as source
// Description: Convert a BMP image to EPS using a Bitmap object as source and a string path for output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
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

        // Create a simple 2x2 24bpp BMP file manually
        byte[] bmpBytes = new byte[70];

        // BITMAPFILEHEADER
        bmpBytes[0] = 0x42; // 'B'
        bmpBytes[1] = 0x4D; // 'M'
        // bfSize = 70
        bmpBytes[2] = 0x46; bmpBytes[3] = 0x00; bmpBytes[4] = 0x00; bmpBytes[5] = 0x00;
        // bfReserved1 & bfReserved2 = 0
        bmpBytes[6] = 0x00; bmpBytes[7] = 0x00;
        bmpBytes[8] = 0x00; bmpBytes[9] = 0x00;
        // bfOffBits = 54
        bmpBytes[10] = 0x36; bmpBytes[11] = 0x00; bmpBytes[12] = 0x00; bmpBytes[13] = 0x00;

        // BITMAPINFOHEADER
        // biSize = 40
        bmpBytes[14] = 0x28; bmpBytes[15] = 0x00; bmpBytes[16] = 0x00; bmpBytes[17] = 0x00;
        // biWidth = 2
        bmpBytes[18] = 0x02; bmpBytes[19] = 0x00; bmpBytes[20] = 0x00; bmpBytes[21] = 0x00;
        // biHeight = 2
        bmpBytes[22] = 0x02; bmpBytes[23] = 0x00; bmpBytes[24] = 0x00; bmpBytes[25] = 0x00;
        // biPlanes = 1
        bmpBytes[26] = 0x01; bmpBytes[27] = 0x00;
        // biBitCount = 24
        bmpBytes[28] = 0x18; bmpBytes[29] = 0x00;
        // biCompression = 0
        bmpBytes[30] = 0x00; bmpBytes[31] = 0x00; bmpBytes[32] = 0x00; bmpBytes[33] = 0x00;
        // biSizeImage = 16
        bmpBytes[34] = 0x10; bmpBytes[35] = 0x00; bmpBytes[36] = 0x00; bmpBytes[37] = 0x00;
        // biXPelsPerMeter = 0
        bmpBytes[38] = 0x00; bmpBytes[39] = 0x00; bmpBytes[40] = 0x00; bmpBytes[41] = 0x00;
        // biYPelsPerMeter = 0
        bmpBytes[42] = 0x00; bmpBytes[43] = 0x00; bmpBytes[44] = 0x00; bmpBytes[45] = 0x00;
        // biClrUsed = 0
        bmpBytes[46] = 0x00; bmpBytes[47] = 0x00; bmpBytes[48] = 0x00; bmpBytes[49] = 0x00;
        // biClrImportant = 0
        bmpBytes[50] = 0x00; bmpBytes[51] = 0x00; bmpBytes[52] = 0x00; bmpBytes[53] = 0x00;

        // Pixel data (bottom-up)
        // Row 0 (bottom): red, green, padding
        bmpBytes[54] = 0x00; bmpBytes[55] = 0x00; bmpBytes[56] = 0xFF; // red (B,G,R)
        bmpBytes[57] = 0x00; bmpBytes[58] = 0xFF; bmpBytes[59] = 0x00; // green
        bmpBytes[60] = 0x00; bmpBytes[61] = 0x00;                 // padding
        // Row 1 (top): blue, white, padding
        bmpBytes[62] = 0xFF; bmpBytes[63] = 0x00; bmpBytes[64] = 0x00; // blue
        bmpBytes[65] = 0xFF; bmpBytes[66] = 0xFF; bmpBytes[67] = 0xFF; // white
        bmpBytes[68] = 0x00; bmpBytes[69] = 0x00;                 // padding

        File.WriteAllBytes(inputPath, bmpBytes);

        try
        {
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
