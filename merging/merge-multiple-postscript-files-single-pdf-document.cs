// Title: Merge multiple PostScript files into a single PDF document while specifying a custom page 
// Description: Merge multiple PostScript files into a single PDF document while specifying a custom page size in PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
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
        // Prepare simple PostScript files
        string ps1Path = "ps1.ps";
        string ps2Path = "ps2.ps";
        File.WriteAllText(ps1Path,
@"%!
/Helvetica findfont 24 scalefont setfont
100 700 moveto
(First PS File) show
showpage");
        File.WriteAllText(ps2Path,
@"%!
/Helvetica findfont 24 scalefont setfont
100 700 moveto
(Second PS File) show
showpage");

        // Combine the PS files into one
        string combinedPath = "combined.ps";
        using (var writer = new StreamWriter(combinedPath, false))
        {
            writer.WriteLine(File.ReadAllText(ps1Path));
            writer.WriteLine(File.ReadAllText(ps2Path));
        }

        // Load the combined PostScript document
        PsDocument document = new PsDocument(combinedPath);

        // Specify custom page size (e.g., 800x600 points)
        var pageSize = new Size(800, 600);
        var pdfOptions = new PdfSaveOptions(false, pageSize);

        // Save as PDF
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
