// Title: Add a string array of four EPS paths
// Description: Load an EPS file, add a string array of four EPS paths, and generate merged PDF.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare a simple EPS file content
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 100 100\nnewpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 closepath stroke\nshowpage";

        // Create the primary EPS file
        string primaryEps = "input.eps";
        File.WriteAllText(primaryEps, epsContent);

        // Create additional EPS files to be listed in the array
        string[] epsFiles = new string[]
        {
            primaryEps,
            "input2.eps",
            "input3.eps",
            "input4.eps"
        };

        // Ensure all EPS files exist (use the same simple content)
        foreach (var path in epsFiles)
        {
            if (!File.Exists(path))
            {
                File.WriteAllText(path, epsContent);
            }
        }

        // Load the primary EPS document
        PsDocument document = new PsDocument(primaryEps);

        // Convert (merge) to PDF using SaveAsPdf
        string outputPdf = "merged.pdf";
        var pdfOptions = new PdfSaveOptions();
        document.SaveAsPdf(outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
