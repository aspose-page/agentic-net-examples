// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine three PS files and three EPS files into a PDF, using default page size.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input files
        string ps1 = "data/sample.ps";
        string ps2 = "data/sample.alt.ps";
        string eps1 = "data/sample.eps";
        string eps2 = "data/sample.alt.eps";

        // Create additional copies to have three PS and three EPS files
        string psCopy = "copy1.ps";
        string epsCopy = "copy1.eps";

        File.Copy(ps1, psCopy, true);
        File.Copy(eps1, epsCopy, true);

        // First document (must be a PS file)
        var firstDoc = new PsDocument(ps1);

        // Files to merge (the rest)
        string[] filesForMerge = new string[]
        {
            ps2,          // second PS
            eps1,         // first EPS
            eps2,         // second EPS
            psCopy,       // third PS (copy)
            epsCopy       // third EPS (copy)
        };

        // Merge to PDF with default page size
        var options = new PdfSaveOptions(); // default options, default page size
        string outputPdf = "merged.pdf";

        firstDoc.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
