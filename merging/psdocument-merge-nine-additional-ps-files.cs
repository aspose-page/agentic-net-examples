// Title: With PsDocument
// Description: Load PS file with PsDocument, merge nine additional PS files from a string array, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Collections.Generic;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Path to the primary PS file
        string primaryPs = "data/sample.ps";

        // Prepare list of additional PS/EPS files to merge (total 9)
        var additionalFiles = new List<string>
        {
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps",
            "data/sample.xmp.eps",
            "data/sample.type3.ps"
        };

        // Create extra temporary copies if needed to reach 9 files
        int copyIndex = 1;
        while (additionalFiles.Count < 9)
        {
            string source = "data/sample.ps";
            string dest = $"temp{copyIndex}.ps";
            File.Copy(source, dest, true);
            additionalFiles.Add(dest);
            copyIndex++;
        }

        // Load the primary PS document
        PsDocument document = new PsDocument(primaryPs);

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Prepare PDF save options with page size
        var pdfOptions = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(595, 842));

        // Merge additional files and save as PDF
        document.MergeToPdf(outputPdf, additionalFiles.ToArray(), pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
