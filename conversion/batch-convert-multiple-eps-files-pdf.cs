// Title: Batch convert multiple EPS files to PDF by iterating through a directory
// Description: Batch convert multiple EPS files to PDF by iterating through a directory and invoking Save.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, pdf, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputDir = "data";
        string[] epsFiles = Directory.GetFiles(inputDir, "*.eps");
        foreach (string epsPath in epsFiles)
        {
            PsDocument document = new PsDocument(epsPath);
            string pdfPath = Path.ChangeExtension(epsPath, ".pdf");
            var options = new PdfSaveOptions(true);
            document.SaveAsPdf(pdfPath, options);
            Console.WriteLine($"Saved {pdfPath}");
        }
    }
}
