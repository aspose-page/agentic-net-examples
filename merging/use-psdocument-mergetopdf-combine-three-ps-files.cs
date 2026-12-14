// Title: Use PsDocument
// Description: Use PsDocument.MergeToPdf to combine three PS files and one EPS file into a PDF with default page size.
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
        string firstPs = "data/sample.ps";
        string secondPs = "data/sample.alt.ps";
        string epsFile = "data/sample.eps";
        string thirdPs = "temp3.ps";

        // Create a third PS file by copying an existing one (need three PS files)
        File.Copy(firstPs, thirdPs, true);

        // Files to merge with the first document
        string[] filesForMerge = new string[] { secondPs, thirdPs, epsFile };

        // Output PDF path
        string outputPdf = "merged.pdf";

        // Create PsDocument from the first PS file
        PsDocument document = new PsDocument(firstPs);

        // Merge and save to PDF with default page size
        PdfSaveOptions options = new PdfSaveOptions();
        document.MergeToPdf(outputPdf, filesForMerge, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
