// Title: Use PsDocument to open a PS file
// Description: Use PsDocument to open a PS file, merge four PS files from a string array, and save PDF.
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
        // Prepare sample PostScript files
        string[] psFiles = new string[]
        {
            "ps1.ps",
            "ps2.ps",
            "ps3.ps",
            "ps4.ps"
        };

        string psContentTemplate = "%!PS-Adobe-3.0\n%%Pages: 1\n%%BoundingBox: 0 0 200 200\nnewpath 0 0 moveto {0} {1} lineto stroke\nshowpage\n";

        for (int i = 0; i < psFiles.Length; i++)
        {
            string content = string.Format(psContentTemplate, 50 + i * 30, 50 + i * 30);
            File.WriteAllText(psFiles[i], content);
        }

        // Merge the PS files by concatenating their streams
        using (MemoryStream mergedStream = new MemoryStream())
        {
            foreach (string file in psFiles)
            {
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    fs.CopyTo(mergedStream);
                }
            }

            mergedStream.Position = 0;

            // Open the merged PS document
            PsDocument document = new PsDocument(mergedStream);

            // Save as PDF
            string outputPdf = "merged.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());

            Console.WriteLine($"Saved {outputPdf}");
        }
    }
}
