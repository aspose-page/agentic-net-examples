// Title: Merge five EPS files into a PDF with page size of 720x960 points
// Description: Merge five EPS files into a PDF with page size of 720x960 points, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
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
        // Prepare five EPS input files in the current directory
        var sourceFiles = new[] { "data/sample.eps", "data/sample.alt.eps" };
        var epsFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string dest = $"input{i + 1}.eps";
            File.Copy(sourceFiles[i % sourceFiles.Length], dest, true);
            epsFiles.Add(dest);
        }

        // First EPS file to create the document
        var firstFile = epsFiles[0];
        var otherFiles = epsFiles.Skip(1).ToArray();

        // Create PsDocument from the first EPS
        var psDoc = new PsDocument(firstFile);

        // Set PDF save options with desired page size (720x960 points)
        var pdfOptions = new PdfSaveOptions(true, new Size(720, 960));

        // Merge the remaining EPS files and save as a single PDF
        psDoc.MergeToPdf("merged.pdf", otherFiles, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
