// Title: Create a PDF from five EPS files
// Description: Create a PDF from five EPS files, explicitly setting custom page size to 720x960 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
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
        // Prepare five EPS input files (copy existing samples)
        string[] sampleSources = { "data/sample.eps", "data/sample.alt.eps" };
        List<string> epsFiles = new List<string>();
        for (int i = 0; i < 5; i++)
        {
            string src = sampleSources[i % sampleSources.Length];
            string dest = $"input{i + 1}.eps";
            File.Copy(src, dest, true);
            epsFiles.Add(dest);
        }

        // First EPS file to create the document
        string firstEps = epsFiles[0];
        string[] otherEps = epsFiles.Skip(1).ToArray();

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEps);

        // Set custom page size 720x960 points for PDF output
        PdfSaveOptions pdfOptions = new PdfSaveOptions(new Size(720, 960));

        // Merge all EPS files into a single PDF
        document.MergeToPdf("output.pdf", otherEps, pdfOptions);

        Console.WriteLine("Saved output.pdf");
    }
}
