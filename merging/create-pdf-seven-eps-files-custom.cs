// Title: Create a PDF from seven EPS files
// Description: Create a PDF from seven EPS files, setting custom page size to 800x1100 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare seven EPS input files by copying existing samples
        var sourceA = Path.Combine("data", "sample.eps");
        var sourceB = Path.Combine("data", "sample.alt.eps");
        var inputs = new List<string>();
        for (int i = 0; i < 7; i++)
        {
            string dest = $"input{i + 1}.eps";
            string src = (i % 2 == 0) ? sourceA : sourceB;
            File.Copy(src, dest, true);
            inputs.Add(dest);
        }

        // Set custom page size 800x1100 points via PdfSaveOptions
        var options = new PdfSaveOptions(true, new Size(800, 1100));

        // Merge EPS files into a single PDF
        var firstDoc = new PsDocument(inputs[0]);
        firstDoc.MergeToPdf("output.pdf", inputs.Skip(1).ToArray(), options);

        Console.WriteLine("Saved output.pdf");
    }
}
