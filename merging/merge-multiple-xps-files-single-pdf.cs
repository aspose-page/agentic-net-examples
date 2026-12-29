// Title: Merge multiple XPS files into a single PDF document
// Description: Merge multiple XPS files into a single PDF document, using default page size and default Flate compression.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create sample XPS files
        for (int i = 1; i <= 3; i++)
        {
            string xpsPath = Path.Combine(dataDir, $"file{i}.xps");
            var doc = new XpsDocument();
            doc.Save(xpsPath);
        }

        // Load the first XPS document
        string firstXps = Path.Combine(dataDir, "file1.xps");
        var firstDoc = new XpsDocument(firstXps);

        // Files to merge with the first document
        string[] filesToMerge = new string[]
        {
            Path.Combine(dataDir, "file2.xps"),
            Path.Combine(dataDir, "file3.xps")
        };

        // Merge to PDF with default options (Flate compression)
        string outputPdf = "merged.pdf";
        firstDoc.MergeToPdf(filesToMerge, outputPdf, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdf}");
    }
}
