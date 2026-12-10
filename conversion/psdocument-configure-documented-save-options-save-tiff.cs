// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save TIFF output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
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
        string psContent = "%!PS-Adobe-3.0\nnewpath 100 100 moveto 200 200 lineto stroke\nshowpage";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        using (FileStream psStream = new FileStream(psPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            // Configure image save options for TIFF
            ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Tiff);
            options.Resolution = 300; // optional, set DPI

            // Convert each page to TIFF bytes
            byte[][] imagesBytes = document.SaveAsImagesBytes(options);

            // Save each page as a TIFF file
            for (int i = 0; i < imagesBytes.Length; i++)
            {
                string outPath = $"output_page{i}.tif";
                File.WriteAllBytes(outPath, imagesBytes[i]);
                Console.WriteLine($"Saved {outPath}");
            }
        }
    }
}
