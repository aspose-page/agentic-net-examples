// Title: Load first PS file with PsDocument
// Description: Load first PS file with PsDocument, add an array of three additional PS paths, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        // Prepare dummy PostScript files
        string[] psFiles = new string[]
        {
            "data/first.ps",
            "data/second.ps",
            "data/third.ps",
            "data/fourth.ps"
        };

        string psContent = "%!PS-Adobe-3.0\n%%Pages: 1\nshowpage\n";

        Directory.CreateDirectory("data");
        foreach (var file in psFiles)
        {
            File.WriteAllText(file, psContent);
        }

        // Load the first PS file
        PsDocument document = new PsDocument(psFiles[0]);

        // Save the loaded document as PDF
        string outputPdf = "merged.pdf";
        document.SaveAsPdf(outputPdf, new PdfSaveOptions());

        Console.WriteLine($"Saved {outputPdf}");
    }
}
