// Title: With PsDocument
// Description: Load PS file with PsDocument, merge five additional PS files defined in a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string firstFile = "data/sample.ps";
        string[] additionalFiles = new string[]
        {
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.xmp.eps",
            "data/sample.type3.ps"
        };

        // Load the first PS document
        PsDocument document = new PsDocument(firstFile);

        // Prepare PDF save options with page size
        PdfSaveOptions pdfOptions = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));

        // Merge the additional PS files and save as PDF
        document.MergeToPdf("merged_output.pdf", additionalFiles, pdfOptions);

        Console.WriteLine("Saved merged_output.pdf");
    }
}
