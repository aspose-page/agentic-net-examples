// Title: Initialize a PsDocument with the PS file
// Description: Initialize a PsDocument with the PS file, merge PS files, and use default Flate compression for PDF output.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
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
        // Prepare sample PostScript files
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        string[] psFiles = new string[]
        {
            Path.Combine(dataDir, "first.ps"),
            Path.Combine(dataDir, "second.ps"),
            Path.Combine(dataDir, "third.ps")
        };

        string psContent = "%!PS-Adobe-3.0\n" +
                           "newpath 100 100 moveto 200 200 lineto stroke\n" +
                           "showpage\n";

        foreach (var file in psFiles)
        {
            File.WriteAllText(file, psContent);
        }

        // Concatenate PS files into a single stream
        using (MemoryStream mergedStream = new MemoryStream())
        {
            foreach (var file in psFiles)
            {
                byte[] bytes = File.ReadAllBytes(file);
                mergedStream.Write(bytes, 0, bytes.Length);
            }
            mergedStream.Position = 0;

            // Initialize PsDocument with the merged stream
            PsDocument document = new PsDocument(mergedStream);

            // Save as PDF using default Flate compression
            string outputPdf = "merged.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPdf}");
        }
    }
}
