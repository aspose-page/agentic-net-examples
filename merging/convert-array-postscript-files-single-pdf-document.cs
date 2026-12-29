// Title: Convert an array of PostScript files to a single PDF document using PdfSaveOptions with cu
// Description: Convert an array of PostScript files to a single PDF document using PdfSaveOptions with custom page size defined.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, convert, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PostScript files (explicitly listed)
        string[] inputFiles = { "data/sample.ps", "data/sample.alt.ps" };
        // Output PDF file
        string outputPdf = "merged.pdf";

        // Create PDF save options with custom page size (e.g., 650x900 points)
        var pdfOptions = new PdfSaveOptions(
            true,
            new Aspose.Page.Drawing.Size(650, 900)
        );

        try
        {
            // Load the first document
            var firstDoc = new PsDocument(inputFiles[0]);

            // Merge the remaining documents into a single PDF
            firstDoc.MergeToPdf(outputPdf, inputFiles.Skip(1).ToArray(), pdfOptions);

            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
