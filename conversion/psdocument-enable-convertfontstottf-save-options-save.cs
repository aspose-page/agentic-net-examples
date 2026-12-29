// Title: With PsDocument
// Description: Load a PS file with PsDocument, enable ConvertFontsToTTF in save options, and save PDF output using PdfSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-tiff/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Load the PostScript file
        var document = new PsDocument("data/sample.ps");

        // Configure PDF save options to convert fonts to TrueType
        var options = new PdfSaveOptions();
        options.ConvertFontsToTTF = true;

        // Save as PDF
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
