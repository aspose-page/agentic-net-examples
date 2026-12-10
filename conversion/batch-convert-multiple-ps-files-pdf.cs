// Title: Batch convert multiple PS files to PDF while using default PdfSaveOptions configuration
// Description: Batch convert multiple PS files to PDF while using default PdfSaveOptions configuration.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] psFiles = { "input1.ps", "input2.ps" };
        string psContent = "%!PS-Adobe-3.0\n" +
                           "/Helvetica findfont 24 scalefont setfont\n" +
                           "100 500 moveto (Hello from PS) show\n" +
                           "showpage\n";

        foreach (var psPath in psFiles)
        {
            File.WriteAllText(psPath, psContent);
        }

        foreach (var psPath in psFiles)
        {
            string pdfPath = Path.ChangeExtension(psPath, ".pdf");
            var document = new PsDocument(psPath);
            document.SaveAsPdf(pdfPath, new PdfSaveOptions());
            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
