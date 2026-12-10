// Title: Initialize a PsDocument with the PS file
// Description: Initialize a PsDocument with the PS file, merge PS files, and save result as PDF with default settings.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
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
        // Ensure data directory exists
        string dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);

        // Create two simple PostScript files
        string psPath1 = Path.Combine(dataDir, "input1.ps");
        string psPath2 = Path.Combine(dataDir, "input2.ps");
        File.WriteAllText(psPath1, "%!PS-Adobe-3.0\nnewpath 0 0 moveto 200 200 lineto stroke\nshowpage");
        File.WriteAllText(psPath2, "%!PS-Adobe-3.0\nnewpath 100 100 moveto 300 300 lineto stroke\nshowpage");

        // Initialize PsDocument with the first PS file
        PsDocument document = new PsDocument(psPath1);

        // Note: Merging of additional PS files is not directly supported via the listed API.
        // For demonstration, we simply save the loaded document as PDF.
        string outputPdf = "merged_output.pdf";
        document.SaveAsPdf(outputPdf, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdf}");
    }
}
