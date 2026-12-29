// Title: Generate a PDF by merging four PS files
// Description: Generate a PDF by merging four PS files, specifying custom page size of 1024x768 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] inputs = {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        string outputPath = "merged.pdf";

        var options = new PdfSaveOptions(true, new Aspose.Page.Drawing.Size(1024, 768));

        var firstDoc = new PsDocument(inputs[0]);
        firstDoc.MergeToPdf(outputPath, inputs.Skip(1).ToArray(), options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
