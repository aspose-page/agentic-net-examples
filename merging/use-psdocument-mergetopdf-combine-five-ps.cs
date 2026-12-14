// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine five PS files and two EPS files into a PDF, using default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Prepare input files: 5 PS and 2 EPS
        var inputFiles = new List<string>();

        // Original PS files
        string ps1 = Path.Combine("data", "sample.ps");
        string ps2 = Path.Combine("data", "sample.alt.ps");
        inputFiles.Add(ps1);
        inputFiles.Add(ps2);

        // Create additional PS copies to reach five
        for (int i = 1; i <= 3; i++)
        {
            string copyPath = $"temp_ps_{i}.ps";
            File.Copy(ps1, copyPath, true);
            inputFiles.Add(copyPath);
        }

        // Original EPS files
        string eps1 = Path.Combine("data", "sample.eps");
        string eps2 = Path.Combine("data", "sample.alt.eps");
        inputFiles.Add(eps1);
        inputFiles.Add(eps2);

        // Ensure we have exactly 7 files (5 PS + 2 EPS)
        if (inputFiles.Count != 7)
            throw new InvalidOperationException("Incorrect number of input files prepared.");

        // First file for the PsDocument constructor
        string firstFile = inputFiles[0];
        // Remaining files to merge
        string[] otherFiles = inputFiles.GetRange(1, inputFiles.Count - 1).ToArray();

        // Output PDF path
        string outputPdf = "merged.pdf";

        try
        {
            // Load the first PS/EPS document
            PsDocument document = new PsDocument(firstFile);

            // Merge all files into a single PDF using default page size
            document.MergeToPdf(outputPdf, otherFiles, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
