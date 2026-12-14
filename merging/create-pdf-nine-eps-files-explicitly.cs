// Title: Create a PDF from nine EPS files
// Description: Create a PDF from nine EPS files, explicitly setting custom page size to 850x1100 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare nine EPS files by copying existing samples
        var epsFiles = new List<string>();
        for (int i = 1; i <= 9; i++)
        {
            string dest = $"input{i}.eps";
            string source = (i % 2 == 1) ? Path.Combine("data", "sample.eps") : Path.Combine("data", "sample.alt.eps");
            File.Copy(source, dest, true);
            epsFiles.Add(dest);
        }

        // First EPS file as the base document
        string firstFile = epsFiles[0];
        string[] otherFiles = epsFiles.GetRange(1, epsFiles.Count - 1).ToArray();

        // Set custom page size 850x1100 points
        var pageSize = new Size(850, 1100);
        var pdfOptions = new PdfSaveOptions(pageSize);

        // Merge all EPS files into a single PDF
        var psDoc = new PsDocument(firstFile);
        psDoc.MergeToPdf("output.pdf", otherFiles, pdfOptions);

        Console.WriteLine("Saved output.pdf");
    }
}
