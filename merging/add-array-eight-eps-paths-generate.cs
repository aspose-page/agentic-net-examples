// Title: Add an array of eight EPS paths
// Description: Load an EPS file, add an array of eight EPS paths, and generate merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare eight EPS files (copy from provided samples)
        var epsFiles = new List<string>();
        for (int i = 0; i < 8; i++)
        {
            string source = (i % 2 == 0) ? "data/sample.eps" : "data/sample.alt.eps";
            string destination = $"input{i + 1}.eps";
            File.Copy(source, destination, true);
            epsFiles.Add(destination);
        }

        // Load the first EPS file
        var firstDocument = new PsDocument(epsFiles[0]);

        // Remaining EPS files to merge
        string[] otherFiles = epsFiles.GetRange(1, epsFiles.Count - 1).ToArray();

        // Merge all EPS files into a single PDF
        var pdfOptions = new PdfSaveOptions();
        firstDocument.MergeToPdf("merged.pdf", otherFiles, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
