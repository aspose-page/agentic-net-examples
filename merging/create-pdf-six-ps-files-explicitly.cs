// Title: Create a PDF from six PS files
// Description: Create a PDF from six PS files, explicitly setting custom page size to 720x960 points before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare six PS input files (copy existing samples)
        string[] sampleSources = { "data/sample.ps", "data/sample.alt.ps" };
        List<string> inputFiles = new List<string>();
        for (int i = 0; i < 6; i++)
        {
            string dest = $"temp{i + 1}.ps";
            File.Copy(sampleSources[i % sampleSources.Length], dest, true);
            inputFiles.Add(dest);
        }

        // First file is the base document
        string firstFile = inputFiles[0];
        string[] otherFiles = inputFiles.Skip(1).ToArray();

        // Create PDF save options with custom page size 720x960 points
        var pdfOptions = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(720, 960));

        // Load the first PS document
        var psDoc = new PsDocument(firstFile);

        // Merge all PS files into a single PDF
        string outputPdf = "merged.pdf";
        psDoc.MergeToPdf(outputPdf, otherFiles, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
