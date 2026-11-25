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
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create two simple PostScript files
        string primaryPath = Path.Combine(dataDir, "primary.ps");
        string secondPath = Path.Combine(dataDir, "second.ps");
        File.WriteAllText(primaryPath,
            "%!PS-Adobe-3.0\n" +
            "/Helvetica findfont 24 scalefont setfont\n" +
            "100 700 moveto (Primary PS) show\n" +
            "showpage\n");
        File.WriteAllText(secondPath,
            "%!PS-Adobe-3.0\n" +
            "/Helvetica findfont 24 scalefont setfont\n" +
            "100 600 moveto (Second PS) show\n" +
            "showpage\n");

        // Combine the PS files into a single stream
        using (MemoryStream combinedStream = new MemoryStream())
        {
            using (FileStream fs = new FileStream(primaryPath, FileMode.Open, FileAccess.Read))
            {
                fs.CopyTo(combinedStream);
            }
            using (FileStream fs = new FileStream(secondPath, FileMode.Open, FileAccess.Read))
            {
                fs.CopyTo(combinedStream);
            }
            combinedStream.Position = 0;

            // Initialize PsDocument with the combined stream
            PsDocument document = new PsDocument(combinedStream);

            // Save merged document as PDF with default options
            string outputPdf = "merged.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPdf}");
        }
    }
}
