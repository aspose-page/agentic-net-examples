// Title: Merge multiple PostScript files into a single PDF document
// Description: Merge multiple PostScript files into a single PDF document, using default Flate compression where applicable.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        try
        {
            string dataDir = "data";
            Directory.CreateDirectory(dataDir);

            string[] psFiles = {
                Path.Combine(dataDir, "input1.ps"),
                Path.Combine(dataDir, "input2.ps"),
                Path.Combine(dataDir, "input3.ps")
            };

            string psTemplate = "%!PS-Adobe-3.0\n/Helvetica findfont 12 scalefont setfont {0} 700 moveto (Page {0}) show showpage\n";

            for (int i = 0; i < psFiles.Length; i++)
            {
                File.WriteAllText(psFiles[i], string.Format(psTemplate, i + 1));
            }

            string mergedPsPath = Path.Combine(dataDir, "merged.ps");
            using (var writer = new StreamWriter(mergedPsPath, false))
            {
                foreach (var file in psFiles)
                {
                    writer.Write(File.ReadAllText(file));
                    writer.WriteLine();
                }
            }

            var document = new PsDocument(mergedPsPath);
            string outputPdf = "merged.pdf";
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
