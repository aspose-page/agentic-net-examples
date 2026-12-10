// Title: Use PsDocument to open a PS file
// Description: Use PsDocument to open a PS file, merge two more PS files, then save using PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare sample PS files
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        string[] psFiles = {
            Path.Combine(dataDir, "input1.ps"),
            Path.Combine(dataDir, "input2.ps"),
            Path.Combine(dataDir, "input3.ps")
        };

        string[] pageTexts = { "Page 1", "Page 2", "Page 3" };
        for (int i = 0; i < psFiles.Length; i++)
        {
            string content = "%!PS-Adobe-3.0\n" +
                             "/Times-Roman findfont 24 scalefont setfont\n" +
                             $"100 700 moveto ({pageTexts[i]}) show\n" +
                             "showpage\n";
            File.WriteAllText(psFiles[i], content);
        }

        // Merge PS files into a temporary combined file
        string mergedPath = Path.Combine(dataDir, "merged.ps");
        using (var mergedStream = new FileStream(mergedPath, FileMode.Create, FileAccess.Write))
        using (var writer = new StreamWriter(mergedStream))
        {
            foreach (var file in psFiles)
            {
                string text = File.ReadAllText(file);
                writer.WriteLine(text);
            }
        }

        // Open merged PS document and save as PDF
        try
        {
            var document = new PsDocument(mergedPath);
            string outputPdf = "output.pdf";
            document.SaveAsPdf(outputPdf, new PdfSaveOptions());
            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
