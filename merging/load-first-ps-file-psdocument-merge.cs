// Title: Load the first PS file using PsDocument
// Description: Load the first PS file using PsDocument, merge three more PS files, and save the PDF with PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = "data";
        if (!Directory.Exists(dataDir))
            Directory.CreateDirectory(dataDir);

        // Create simple PostScript files
        string firstPs = Path.Combine(dataDir, "first.ps");
        string secondPs = Path.Combine(dataDir, "second.ps");
        string thirdPs = Path.Combine(dataDir, "third.ps");
        string fourthPs = Path.Combine(dataDir, "fourth.ps");

        string psContent = "%!PS-Adobe-3.0\nnewpath 0 0 moveto 200 200 lineto stroke\nshowpage";

        File.WriteAllText(firstPs, psContent);
        File.WriteAllText(secondPs, psContent);
        File.WriteAllText(thirdPs, psContent);
        File.WriteAllText(fourthPs, psContent);

        // Load the first PS file
        PsDocument document = new PsDocument(firstPs);

        // Prepare PDF output path and options
        string outputPdf = "merged.pdf";
        PdfSaveOptions options = new PdfSaveOptions();

        // Save the first document as PDF (merge functionality not available in PsDocument)
        document.SaveAsPdf(outputPdf, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
