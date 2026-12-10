// Title: Configure PdfSaveOptions to specify AdditionalFontsFolders
// Description: Configure PdfSaveOptions to specify AdditionalFontsFolders, then convert a PS file to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        string psPath = "input.ps";
        string psContent = "%!PS-Adobe-3.0\n" +
                           "/Helvetica findfont 24 scalefont setfont\n" +
                           "100 700 moveto (Hello, Aspose.Page!) show\n" +
                           "showpage\n";
        File.WriteAllText(psPath, psContent);

        // Output PDF path
        string pdfPath = "output.pdf";

        // Load the PS document
        var document = new PsDocument(psPath);

        // Configure PDF save options with additional fonts folder
        var options = new PdfSaveOptions();
        options.AdditionalFontsFolders = new string[] { "." };

        // Convert PS to PDF
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
