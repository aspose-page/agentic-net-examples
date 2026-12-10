// Title: Specify the output image width
// Description: Load a PS file, specify the output image width and height through image save options, and save TIFF output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, tiff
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
using Aspose.Page.Drawing;
using Aspose.Page.Drawing.Imaging;

class Program
{
    static void Main()
    {
        string psPath = "sample.ps";
        string outputFolder = ".";
        string outputBaseName = "output";

        // Create a simple PostScript file
        File.WriteAllText(psPath, "%!PS-Adobe-3.0\nnewpath 100 100 moveto 200 200 lineto stroke\nshowpage");

        try
        {
            // Load the PS document
            PsDocument document = new PsDocument(psPath);

            // Specify image size and format (TIFF)
            ImageSaveOptions options = new ImageSaveOptions(new Size(800, 600), ImageFormat.Tiff);

            // Save as TIFF image(s)
            document.SaveAsImage(options, outputFolder, outputBaseName);

            string outputPath = Path.Combine(outputFolder, outputBaseName + ".tif");
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
