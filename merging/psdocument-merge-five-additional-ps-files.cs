// Title: With PsDocument
// Description: Load PS file with PsDocument, merge five additional PS files defined in a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Primary PostScript file
        string primaryPs = Path.Combine("data", "sample.ps");

        // Additional PostScript/EPS files to merge
        string[] additionalFiles = new string[]
        {
            Path.Combine("data", "sample.alt.ps"),
            Path.Combine("data", "sample.eps"),
            Path.Combine("data", "sample.alt.eps"),
            Path.Combine("data", "sample.ps"),
            Path.Combine("data", "sample.alt.ps")
        };

        // Create a combined PostScript file by concatenating the primary and additional files
        string combinedPs = Path.Combine("data", "combined.ps");
        Directory.CreateDirectory(Path.GetDirectoryName(combinedPs));

        // Write primary content
        File.WriteAllText(combinedPs, File.ReadAllText(primaryPs));

        // Append each additional file's content
        foreach (var file in additionalFiles)
        {
            File.AppendAllText(combinedPs, Environment.NewLine + File.ReadAllText(file));
        }

        // Load the combined PostScript document
        var psDocument = new PsDocument(combinedPs);

        // PDF save options (default)
        var pdfOptions = new PdfSaveOptions();

        // Save the merged document as PDF
        string outputPdf = "merged.pdf";
        psDocument.SaveAsPdf(outputPdf, pdfOptions);
    }
}
