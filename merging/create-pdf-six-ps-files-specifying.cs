// Title: Create a PDF from six PS files
// Description: Create a PDF from six PS files, specifying custom page size of 900x1200 points via SaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare list of six PS/EPS input files
        var inputs = new System.Collections.Generic.List<string>
        {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Create two additional copies to reach six files
        for (int i = 0; i < 2; i++)
        {
            string source = (i % 2 == 0) ? "data/sample.ps" : "data/sample.eps";
            string dest = $"temp_extra_{i + 1}.ps";
            File.Copy(source, dest, true);
            inputs.Add(dest);
        }

        // First file is the base document; the rest will be merged
        string firstFile = inputs[0];
        string[] otherFiles = inputs.Skip(1).ToArray();

        // Set custom page size 900x1200 points
        var pdfOptions = new PdfSaveOptions(new Size(900, 1200));

        // Merge all PS/EPS files into a single PDF
        new PsDocument(firstFile).MergeToPdf("merged.pdf", otherFiles, pdfOptions);

        Console.WriteLine("Saved merged.pdf");
    }
}
