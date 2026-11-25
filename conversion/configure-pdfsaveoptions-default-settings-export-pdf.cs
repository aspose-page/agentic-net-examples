// Title: Configure PdfSaveOptions with default settings
// Description: Load a PS file, configure PdfSaveOptions with default settings, and export to PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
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
        string psPath = "input.ps";
        string pdfPath = "output.pdf";

        // Create a simple PostScript file
        File.WriteAllText(psPath, "%!PS-Adobe-3.0\n/Helvetica findfont 24 scalefont setfont\n100 700 moveto (Hello, PDF!) show\nshowpage");

        try
        {
            // Load the PS document
            var document = new PsDocument(psPath);

            // Configure PDF save options with default settings
            var options = new PdfSaveOptions();

            // Export to PDF
            document.SaveAsPdf(pdfPath, options);

            Console.WriteLine($"Saved {pdfPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
