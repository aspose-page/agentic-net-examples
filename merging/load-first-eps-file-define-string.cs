// Title: Load first EPS file
// Description: Load first EPS file, define a string array of three additional EPS files, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Path to the first EPS file
        string firstEps = Path.Combine("data", "sample.eps");

        // Define three additional EPS files, creating them by copying an existing sample
        string[] additionalEps = new string[]
        {
            "extra1.eps",
            "extra2.eps",
            "extra3.eps"
        };

        string sourceSample = Path.Combine("data", "sample.alt.eps");
        foreach (string dest in additionalEps)
        {
            File.Copy(sourceSample, dest, true);
        }

        // Load the first EPS document
        PsDocument document = new PsDocument(firstEps);

        // Prepare PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Merge the additional EPS files into a single PDF
        string outputPdf = "merged.pdf";
        document.MergeToPdf(outputPdf, additionalEps, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
