// Title: Use PsDocument to open a PS file
// Description: Use PsDocument to open a PS file, merge four PS files from a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PS/EPS files to merge
        string[] inputs = {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // First file and the rest to merge
        string firstFile = inputs[0];
        string[] otherFiles = inputs.Skip(1).ToArray();

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Save options (suppress errors)
        var pdfOptions = new PdfSaveOptions(true);

        // Merge PS/EPS files into a single PDF
        new PsDocument(firstFile).MergeToPdf(outputPdf, otherFiles, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
