// Title: Convert an array of PostScript files to a single PDF document using PdfSaveOptions without
// Description: Convert an array of PostScript files to a single PDF document using PdfSaveOptions without specifying a page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string[] psFiles = new[] { "data/sample.ps", "data/sample.alt.ps", "data/sample.eps" };
        string outputPdf = "merged.pdf";

        if (!File.Exists(psFiles[0]))
            throw new FileNotFoundException($"File not found: {psFiles[0]}");

        PsDocument document = new PsDocument(psFiles[0]);
        string[] otherFiles = psFiles.Skip(1).ToArray();

        document.MergeToPdf(outputPdf, otherFiles, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdf}");
    }
}
