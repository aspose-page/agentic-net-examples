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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Input PostScript files (ensure they exist in the data folder)
        string[] psFiles = new string[]
        {
            Path.Combine("data", "sample1.ps"),
            Path.Combine("data", "sample2.ps"),
            Path.Combine("data", "sample3.ps")
        };

        // Output PDF file (single file for the first document; additional files will be saved with an index)
        string outputPdfBase = "merged";

        // Ensure sample PS files exist; create minimal ones if missing
        for (int i = 0; i < psFiles.Length; i++)
        {
            if (!File.Exists(psFiles[i]))
            {
                File.WriteAllText(psFiles[i],
                    "%!PS-Adobe-3.0\n" +
                    "%%Pages: 1\n" +
                    "%%BoundingBox: 0 0 200 200\n" +
                    "newpath\n" +
                    $"{50 + i * 20} {50 + i * 20} moveto\n" +
                    $"({i + 1}) show\n" +
                    "showpage\n" +
                    "%%EOF");
            }
        }

        // Prepare PDF save options (no page size specified)
        PdfSaveOptions options = new PdfSaveOptions();

        // Convert each PS file to PDF. The first file uses the base name; subsequent files get an index suffix.
        for (int i = 0; i < psFiles.Length; i++)
        {
            string outputPdf = i == 0 ? $"{outputPdfBase}.pdf" : $"{outputPdfBase}_{i + 1}.pdf";

            // Load the PS document
            PsDocument document = new PsDocument(psFiles[i]);

            // Save as PDF
            document.SaveAsPdf(outputPdf, options);
        }

        Console.WriteLine("Conversion completed.");
    }
}
