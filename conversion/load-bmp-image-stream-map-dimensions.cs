// Title: Load a BMP image from a stream
// Description: Load a BMP image from a stream, map dimensions, and save to EPS using default PsSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, bmp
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
        // Create a simple 2x2 24‑bit BMP image in memory
        byte[] bmpBytes = new byte[70];
        // BMP file header (14 bytes)
        bmpBytes[0] = 0x42; // 'B'
        bmpBytes[1] = 0x4D; // 'M'
        // File size = 70 bytes
        bmpBytes[2] = 0x46; bmpBytes[3] = 0x00; bmpBytes[4] = 0x00; bmpBytes[5] = 0x00;
        // Reserved fields
        bmpBytes[6] = 0x00; bmpBytes[7] = 0x00;
        bmpBytes[8] = 0x00; bmpBytes[9] = 0x00;
        // Pixel data offset = 54 bytes
        bmpBytes[10] = 0x36; bmpBytes[11] = 0x00; bmpBytes[12] = 0x00; bmpBytes[13] = 0x00;

        // DIB header (BITMAPINFOHEADER, 40 bytes)
        // Header size
        bmpBytes[14] = 0x28; bmpBytes[15] = 0x00; bmpBytes[16] = 0x00; bmpBytes[17] = 0x00;
        // Width = 2
        bmpBytes[18] = 0x02; bmpBytes[19] = 0x00; bmpBytes[20] = 0x00; bmpBytes[21] = 0x00;
        // Height = 2
        bmpBytes[22] = 0x02; bmpBytes[23] = 0x00; bmpBytes[24] = 0x00; bmpBytes[25] = 0x00;
        // Planes = 1
        bmpBytes[26] = 0x01; bmpBytes[27] = 0x00;
        // Bits per pixel = 24
        bmpBytes[28] = 0x18; bmpBytes[29] = 0x00;
        // Compression = 0 (BI_RGB)
        bmpBytes[30] = 0x00; bmpBytes[31] = 0x00; bmpBytes[32] = 0x00; bmpBytes[33] = 0x00;
        // Image size = 16 bytes
        bmpBytes[34] = 0x10; bmpBytes[35] = 0x00; bmpBytes[36] = 0x00; bmpBytes[37] = 0x00;
        // X pixels per meter
        bmpBytes[38] = 0x00; bmpBytes[39] = 0x00; bmpBytes[40] = 0x00; bmpBytes[41] = 0x00;
        // Y pixels per meter
        bmpBytes[42] = 0x00; bmpBytes[43] = 0x00; bmpBytes[44] = 0x00; bmpBytes[45] = 0x00;
        // Colors used
        bmpBytes[46] = 0x00; bmpBytes[47] = 0x00; bmpBytes[48] = 0x00; bmpBytes[49] = 0x00;
        // Important colors
        bmpBytes[50] = 0x00; bmpBytes[51] = 0x00; bmpBytes[52] = 0x00; bmpBytes[53] = 0x00;

        // Pixel data (bottom row first, each row padded to 4 bytes)
        // Bottom row: red, green
        bmpBytes[54] = 0x00; bmpBytes[55] = 0x00; bmpBytes[56] = 0xFF; // Red (B,G,R)
        bmpBytes[57] = 0x00; bmpBytes[58] = 0xFF; bmpBytes[59] = 0x00; // Green
        bmpBytes[60] = 0x00; bmpBytes[61] = 0x00; // padding
        // Top row: blue, white
        bmpBytes[62] = 0xFF; bmpBytes[63] = 0x00; bmpBytes[64] = 0x00; // Blue
        bmpBytes[65] = 0xFF; bmpBytes[66] = 0xFF; bmpBytes[67] = 0xFF; // White
        bmpBytes[68] = 0x00; bmpBytes[69] = 0x00; // padding

        using (MemoryStream bmpStream = new MemoryStream(bmpBytes))
        using (FileStream epsStream = new FileStream("output.eps", FileMode.Create, FileAccess.Write))
        {
            // Ensure the input stream is positioned at the beginning
            bmpStream.Position = 0;

            // Use default PsSaveOptions
            PsSaveOptions options = new PsSaveOptions();

            // Save the BMP image as EPS
            PsDocument.SaveImageAsEps(bmpStream, epsStream, options);
        }

        Console.WriteLine("Saved output.eps");
    }
}
