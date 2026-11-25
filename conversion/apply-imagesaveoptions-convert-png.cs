// Title: Apply ImageSaveOptions
// Description: Load a PS file, apply ImageSaveOptions, and convert to PNG.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-jpg/
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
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
        string psPath = "input.ps";
        string psContent = "%!PS-Adobe-3.0\nnewpath 100 100 moveto 200 200 lineto stroke\nshowpage";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        PsDocument document = new PsDocument(psPath);

        // Set image save options (PNG format)
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Png);

        // Convert PS to PNG and get image bytes for each page
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        // Save each page image to a PNG file
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outPath = $"output{i}.png";
            File.WriteAllBytes(outPath, imagesBytes[i]);
            Console.WriteLine($"Saved {outPath}");
        }
    }
}
