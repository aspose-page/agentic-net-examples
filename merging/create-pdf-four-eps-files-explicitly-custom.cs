// Title: Create a PDF from four EPS files
// Description: Create a PDF from four EPS files, explicitly setting custom page size to 700x950 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare four EPS input files
        string[] sourceSamples = { "data/sample.eps", "data/sample.alt.eps" };
        string[] inputs = new string[4];
        for (int i = 0; i < 4; i++)
        {
            string dest = $"input{i + 1}.eps";
            File.Copy(sourceSamples[i % sourceSamples.Length], dest, true);
            inputs[i] = dest;
        }

        // First EPS file to create the document
        string firstEps = inputs[0];
        // Remaining EPS files to merge
        string[] otherEps = new string[] { inputs[1], inputs[2], inputs[3] };

        // Create PsDocument from the first EPS
        PsDocument document = new PsDocument(firstEps);

        // Set custom page size 700x950 points and suppress errors
        PdfSaveOptions options = new PdfSaveOptions(true, new Size(700, 950));

        // Merge all EPS files into a single PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, otherEps, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
