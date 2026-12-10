// Title: With PsDocument
// Description: Load a PS file with PsDocument, configure the documented save options, and save PDF output using PdfSaveOptions.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = "data";
        if (!Directory.Exists(dataDir))
        {
            Directory.CreateDirectory(dataDir);
        }

        // Create a simple PostScript file if it does not exist
        string psPath = Path.Combine(dataDir, "input.ps");
        if (!File.Exists(psPath))
        {
            string psContent = "%!PS-Adobe-3.0\n" +
                               "/Helvetica findfont 12 scalefont setfont\n" +
                               "100 700 moveto (Hello, PDF!) show\n" +
                               "showpage\n";
            File.WriteAllText(psPath, psContent);
        }

        // Load the PS document
        PsDocument document = new PsDocument(psPath);

        // Configure PDF save options (suppress errors)
        PdfSaveOptions options = new PdfSaveOptions(true);

        // Save as PDF
        string pdfPath = "output.pdf";
        document.SaveAsPdf(pdfPath, options);

        Console.WriteLine($"Saved {pdfPath}");
    }
}
