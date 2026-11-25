// Title: From a PS file
// Description: Create a PsDocument from a PS file, set AdditionalFontsFolders, and export to BMP.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, bmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        // Prepare a simple PostScript file
        string psPath = "sample.ps";
        File.WriteAllText(psPath,
            "%!PS-Adobe-3.0\nnewpath 100 100 moveto 200 200 lineto stroke\nshowpage");

        // Ensure a fonts folder exists (can be empty)
        string fontsFolder = "fonts";
        Directory.CreateDirectory(fontsFolder);

        // Load the PS document
        var document = new PsDocument(psPath);

        // Configure image save options for BMP output
        var options = new ImageSaveOptions(true); // suppress non‑critical errors
        options.ImageFormat = ImageFormat.Bmp;
        options.AdditionalFontsFolders = new[] { fontsFolder };

        // Convert and obtain image bytes
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        // Save each page as a BMP file
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outPath = $"out_image{i}.bmp";
            File.WriteAllBytes(outPath, imagesBytes[i]);
        }

        Console.WriteLine($"Saved {imagesBytes.Length} BMP file(s) from {psPath}");
    }
}
