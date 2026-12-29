// Title: Initialize a PsDocument with the PS file
// Description: Initialize a PsDocument with the PS file, merge PS files, and save PDF with custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Input PostScript files
        string ps1 = Path.Combine("data", "sample.ps");
        string ps2 = Path.Combine("data", "sample.alt.ps");

        // Create a merged PostScript file by concatenating the inputs
        string mergedPs = "merged.ps";
        using (var outStream = new FileStream(mergedPs, FileMode.Create, FileAccess.Write))
        {
            foreach (string src in new[] { ps1, ps2 })
            {
                using (var inStream = new FileStream(src, FileMode.Open, FileAccess.Read))
                {
                    inStream.CopyTo(outStream);
                }
            }
        }

        // Initialize PsDocument with the merged file
        PsDocument document = new PsDocument(mergedPs);

        // Define custom page size (width x height) in points
        var pageSize = new Size(650, 900);
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.Size = pageSize;

        // Save as PDF with the custom page size
        string outputPdf = "merged_output.pdf";
        document.SaveAsPdf(outputPdf, pdfOptions);
    }
}
