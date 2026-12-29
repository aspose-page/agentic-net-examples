// Title: Merge five PS files into a PDF
// Description: Merge five PS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input PS/EPS files (ensure they exist in the data folder)
        string[] inputFiles = new[]
        {
            Path.Combine("data", "sample.ps"),
            Path.Combine("data", "sample.alt.ps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.ps") // reuse one file to have five inputs
        };

        // Verify all input files exist
        foreach (var file in inputFiles)
        {
            if (!File.Exists(file))
                throw new FileNotFoundException($"Input file not found: {file}");
        }

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Create PdfSaveOptions (suppress errors)
        var pdfOptions = new PdfSaveOptions(true);

        // Load the first PS/EPS document
        var firstDoc = new PsDocument(inputFiles[0]);

        // Merge the remaining files into a single PDF
        // MergeToPdf is called on the first document, passing the other files
        firstDoc.MergeToPdf(outputPdf, inputFiles.Skip(1).ToArray(), pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
