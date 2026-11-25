// Title: Merge multiple PostScript files into a single PDF document using PdfSaveOptions with the d
// Description: Merge multiple PostScript files into a single PDF document using PdfSaveOptions with the default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Create simple PostScript files
        string psFile1 = "ps1.ps";
        string psFile2 = "ps2.ps";
        File.WriteAllText(psFile1,
            "%!PS-Adobe-3.0\n" +
            "/Helvetica findfont 24 scalefont setfont\n" +
            "100 700 moveto (Page 1) show\n" +
            "showpage\n");
        File.WriteAllText(psFile2,
            "%!PS-Adobe-3.0\n" +
            "/Helvetica findfont 24 scalefont setfont\n" +
            "100 700 moveto (Page 2) show\n" +
            "showpage\n");

        // Combine the PS files into a single stream
        using (MemoryStream combinedStream = new MemoryStream())
        {
            foreach (string psPath in new[] { psFile1, psFile2 })
            {
                byte[] bytes = File.ReadAllBytes(psPath);
                combinedStream.Write(bytes, 0, bytes.Length);
                // Ensure a newline between files
                combinedStream.WriteByte((byte)'\n');
            }
            combinedStream.Position = 0;

            // Load the combined PostScript document
            PsDocument document = new PsDocument(combinedStream);

            // Save as PDF with default page size
            string outputPdf = "merged.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPdf}");
        }

        // Clean up temporary PS files
        File.Delete(psFile1);
        File.Delete(psFile2);
    }
}
