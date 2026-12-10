// Title: Load a PS input stream
// Description: Load a PS input stream, render TIFF image bytes, and persist them without intermediate document files.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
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
        // Create a simple PostScript content
        string psContent = "%!PS-Adobe-3.0\n" +
                           "newpath 100 100 moveto 200 200 lineto stroke\n" +
                           "showpage";
        byte[] psBytes = System.Text.Encoding.ASCII.GetBytes(psContent);

        // Load PS document from stream
        using (MemoryStream psStream = new MemoryStream(psBytes))
        {
            PsDocument document = new PsDocument(psStream);

            // Set image save options for TIFF format
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
            options.Resolution = 300; // optional resolution

            // Convert PS to TIFF bytes (one array per page)
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page's TIFF bytes to a file
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outputPath = $"output_page{i}.tiff";
                File.WriteAllBytes(outputPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
    }
}
