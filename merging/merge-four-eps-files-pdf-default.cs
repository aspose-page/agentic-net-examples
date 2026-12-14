// Title: Merge four EPS files into a PDF using default page dimensions
// Description: Merge four EPS files into a PDF using default page dimensions, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare four EPS input files
        var sourceA = "data/sample.eps";
        var sourceB = "data/sample.alt.eps";
        var inputs = new List<string>();

        for (int i = 0; i < 4; i++)
        {
            string dest = $"input{i + 1}.eps";
            string src = (i % 2 == 0) ? sourceA : sourceB;
            File.Copy(src, dest, true);
            inputs.Add(dest);
        }

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Open the first EPS document
        var firstDoc = new PsDocument(inputs[0]);

        // Merge the remaining EPS files into a single PDF
        var otherFiles = inputs.Skip(1).ToArray();
        var pdfOptions = new PdfSaveOptions(); // default options, default page size
        firstDoc.MergeToPdf(outputPdf, otherFiles, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
