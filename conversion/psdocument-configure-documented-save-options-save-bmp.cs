// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save BMP output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, image, bmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-bmp/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        PsDocument document = new PsDocument(psPath);

        // Configure image save options for BMP format
        ImageSaveOptions options = new ImageSaveOptions(ImageFormat.Bmp);
        options.Resolution = 96f; // optional resolution

        // Save each page as BMP image files in the current directory with prefix "page"
        document.SaveAsImage(options, ".", "page");

        Console.WriteLine($"Saved BMP images from {psPath} to current directory.");
    }
}
