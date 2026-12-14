// Title: Initialize a PsDocument with the primary PS file
// Description: Initialize a PsDocument with the primary PS file and merge PS files into one PDF using default settings.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string primaryPs = "data/sample.ps";
        string[] filesForMerge = new string[] { "data/sample.alt.ps", "data/sample.eps" };
        string outputPdf = "merged.pdf";

        try
        {
            // Initialize the primary PS document
            PsDocument document = new PsDocument(primaryPs);

            // Create PDF save options with default settings
            PdfSaveOptions options = new PdfSaveOptions();

            // Merge the primary document with the additional PS/EPS files and save as PDF
            document.MergeToPdf(outputPdf, filesForMerge, options);

            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
