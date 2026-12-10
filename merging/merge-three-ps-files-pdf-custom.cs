// Title: Merge three PS files into a PDF
// Description: Merge three PS files into a PDF, setting custom page size to 560x800 points via SaveOptions before saving.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare three simple PostScript files
        string[] psFiles = { "ps1.ps", "ps2.ps", "ps3.ps" };
        string[] texts = { "First page", "Second page", "Third page" };
        for (int i = 0; i < psFiles.Length; i++)
        {
            string content = "%!PS-Adobe-3.0\n" +
                             "/Helvetica findfont 24 scalefont setfont\n" +
                             $"100 700 moveto ({texts[i]}) show\n" +
                             "showpage\n";
            File.WriteAllText(psFiles[i], content);
        }

        // Concatenate the PS files into a single stream
        using (MemoryStream combinedStream = new MemoryStream())
        {
            foreach (string file in psFiles)
            {
                byte[] data = File.ReadAllBytes(file);
                combinedStream.Write(data, 0, data.Length);
            }
            combinedStream.Position = 0;

            // Load the combined PS document
            PsDocument document = new PsDocument(combinedStream);

            // Set custom page size 560x800 points via PdfSaveOptions
            PdfSaveOptions options = new PdfSaveOptions(new Size(560, 800));

            // Save merged PDF
            string outputPath = "merged.pdf";
            document.SaveAsPdf(outputPath, options);

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
