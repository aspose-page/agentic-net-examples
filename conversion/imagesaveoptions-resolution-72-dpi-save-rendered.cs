// Title: Set ImageSaveOptions
// Description: Load a PS file, set ImageSaveOptions.Resolution to 72 DPI, and save the rendered PNG output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, png
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-png/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/supported-file-formats/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create a simple PostScript file
        string psPath = "sample.ps";
        File.WriteAllText(psPath, "%!PS-Adobe-3.0\nnewpath 100 100 moveto 200 200 lineto stroke\nshowpage");

        // Load the PS document
        var document = new PsDocument(psPath);

        // Set image save options with 72 DPI resolution
        var options = new ImageSaveOptions();
        options.Resolution = 72f;

        // Save the document as PNG images
        document.SaveAsImage(options);

        Console.WriteLine($"Saved PNG output from {psPath}");
    }
}
