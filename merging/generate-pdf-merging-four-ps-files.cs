// Title: Generate a PDF by merging four PS files
// Description: Generate a PDF by merging four PS files, specifying custom page size of 1024x768 points.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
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
        // Prepare four simple PostScript files
        string[] psFiles = new string[4];
        for (int i = 0; i < 4; i++)
        {
            psFiles[i] = $"file{i + 1}.ps";
            string content = "%!PS-Adobe-3.0\n" +
                             "/Helvetica findfont 24 scalefont setfont\n" +
                             $"{100 + i * 10} {700 - i * 20} moveto (File " + (i + 1) + ") show\n" +
                             "showpage\n";
            File.WriteAllText(psFiles[i], content);
        }

        // First file is the base document
        PsDocument document = new PsDocument(psFiles[0]);

        // Remaining files to merge
        string[] filesForMerge = new string[] { psFiles[1], psFiles[2], psFiles[3] };

        // Set custom page size 1024x768 points and suppress errors
        PdfSaveOptions options = new PdfSaveOptions(true, new Size(1024, 768));

        string outputPdf = "merged.pdf";

        try
        {
            document.MergeToPdf(outputPdf, filesForMerge, options);
            Console.WriteLine($"Saved {outputPdf}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
