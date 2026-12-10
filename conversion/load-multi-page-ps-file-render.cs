// Title: Load a multi-page PS file
// Description: Load a multi-page PS file, render its pages as TIFF image bytes, and save separate TIFF files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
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
        // Prepare a simple multi-page PostScript file
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string psPath = Path.Combine(dataDir, "sample.ps");
        string psContent = "%!PS-Adobe-3.0\n" +
                           "%%Pages: 2\n" +
                           "%%BoundingBox: 0 0 200 200\n" +
                           "%%Page: 1 1\n" +
                           "newpath 50 50 moveto 150 150 lineto stroke\n" +
                           "showpage\n" +
                           "%%Page: 2 2\n" +
                           "newpath 150 50 moveto 50 150 lineto stroke\n" +
                           "showpage\n" +
                           "%%EOF";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        PsDocument document = new PsDocument(psPath);

        // Set image save options for TIFF format
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);

        // Convert each page to TIFF bytes
        byte[][] imagesBytes = document.SaveAsImagesBytes(options);

        // Save each page as a separate TIFF file
        for (int i = 0; i < imagesBytes.Length; i++)
        {
            string outPath = $"output_page_{i + 1}.tiff";
            File.WriteAllBytes(outPath, imagesBytes[i]);
            Console.WriteLine($"Saved {outPath}");
        }
    }
}
