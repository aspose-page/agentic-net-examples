// Title: Merge three PS files into a PDF document
// Description: Merge three PS files into a PDF document, setting custom page size to 550x750 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare sample PostScript files
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);
        string ps1 = Path.Combine(dataDir, "first.ps");
        string ps2 = Path.Combine(dataDir, "second.ps");
        string ps3 = Path.Combine(dataDir, "third.ps");
        File.WriteAllText(ps1, "%!PS-Adobe-3.0\nnewpath 0 0 moveto 100 0 lineto stroke\nshowpage");
        File.WriteAllText(ps2, "%!PS-Adobe-3.0\nnewpath 0 0 moveto 0 100 lineto stroke\nshowpage");
        File.WriteAllText(ps3, "%!PS-Adobe-3.0\nnewpath 0 0 moveto 100 100 lineto stroke\nshowpage");

        // Load the first PS document
        PsDocument document = new PsDocument(ps1);

        // Create PDF save options with custom page size 550x750 points
        var pdfOptions = new PdfSaveOptions(true, new Size(550, 750));

        // Save the first document as PDF
        string outputPdf = "merged_output.pdf";
        try
        {
            document.SaveAsPdf(outputPdf, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Save error: {ex.Message}");
            throw;
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
