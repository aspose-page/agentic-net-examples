// Title: Merge four PS files into a PDF
// Description: Merge four PS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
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

class Program
{
    static void Main()
    {
        string[] psFiles = { "ps1.ps", "ps2.ps", "ps3.ps", "ps4.ps" };
        string mergedPs = "merged.ps";
        string outputPdf = "merged.pdf";

        // Create simple PS files
        for (int i = 0; i < psFiles.Length; i++)
        {
            string content = "%!PS-Adobe-3.0\n" +
                             "/Helvetica findfont 24 scalefont setfont\n" +
                             $"100 {700 - i * 100} moveto (Page {i + 1}) show\n" +
                             "showpage\n";
            File.WriteAllText(psFiles[i], content);
        }

        // Concatenate PS files into one
        using (var mergedStream = new FileStream(mergedPs, FileMode.Create, FileAccess.Write))
        {
            foreach (var file in psFiles)
            {
                using (var src = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    src.CopyTo(mergedStream);
                }
            }
        }

        // Load merged PS and save as PDF
        try
        {
            var document = new PsDocument(mergedPs);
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
