// Title: With PsDocument
// Description: Load a PS file with PsDocument, enable ConvertFontsToTTF in save options, and save PNG output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare a simple PostScript file
        string psPath = "sample.ps";
        string psContent = "%!PS-Adobe-3.0\n" +
                           "newpath\n" +
                           "100 100 moveto\n" +
                           "200 200 lineto\n" +
                           "stroke\n" +
                           "showpage\n";
        File.WriteAllText(psPath, psContent);

        // Load the PS document
        using (FileStream psStream = new FileStream(psPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            // Configure image save options
            ImageSaveOptions options = new ImageSaveOptions();
            // Enable conversion of fonts to TrueType (if supported)
            options.ConvertFontsToTTF = true;

            // Save each page as PNG in the current directory
            document.SaveAsImage(options, ".", "output");

            Console.WriteLine("Saved PNG images to current directory.");
        }
    }
}
