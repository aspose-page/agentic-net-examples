// Title: Combine six PS files into a PDF using default page size without custom settings
// Description: Combine six PS files into a PDF using default page size without custom settings.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        string dataDir = "data";
        Directory.CreateDirectory(dataDir);

        // Create six simple PS files
        string[] psFiles = new string[6];
        for (int i = 0; i < 6; i++)
        {
            psFiles[i] = Path.Combine(dataDir, $"input{i + 1}.ps");
            File.WriteAllText(psFiles[i],
                "%!PS-Adobe-3.0\n" +
                $"% Simple page {i + 1}\n" +
                "72 720 moveto\n" +
                $"({i + 1}) show\n" +
                "showpage\n");
        }

        // Combine all PS files into a single PS file
        string combinedPs = Path.Combine(dataDir, "combined.ps");
        using (var writer = new StreamWriter(combinedPs, false))
        {
            foreach (var file in psFiles)
            {
                writer.Write(File.ReadAllText(file));
                writer.WriteLine(); // Ensure separation between files
            }
        }

        // Load the combined PS file
        PsDocument document = new PsDocument(combinedPs);

        // Use default PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Save the merged result as PDF
        string outputPdf = Path.Combine(dataDir, "merged.pdf");
        document.SaveAsPdf(outputPdf, pdfOptions);
        Console.WriteLine($"Saved {outputPdf}");
    }
}
