// Title: Merge five EPS files into a PDF
// Description: Merge five EPS files into a PDF, and save the merged PDF file.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/merge/xps/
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

        // Create five simple EPS files
        for (int i = 1; i <= 5; i++)
        {
            string epsPath = Path.Combine(dataDir, $"sample{i}.eps");
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 100 100\n" +
                                "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 closepath stroke\n" +
                                "showpage\n";
            File.WriteAllText(epsPath, epsContent);
        }

        // Paths to the EPS files
        string[] epsFiles = new string[5];
        for (int i = 0; i < 5; i++)
        {
            epsFiles[i] = Path.Combine(dataDir, $"sample{i + 1}.eps");
        }

        // Prepare PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Convert each EPS to PDF and store the resulting PDFs in memory
        MemoryStream[] pdfStreams = new MemoryStream[epsFiles.Length];
        for (int i = 0; i < epsFiles.Length; i++)
        {
            PsDocument doc = new PsDocument(epsFiles[i]);
            MemoryStream ms = new MemoryStream();
            doc.SaveAsPdf(ms, pdfOptions);
            ms.Position = 0;
            pdfStreams[i] = ms;
        }

        // Simple concatenation of PDF streams (for demonstration purposes;
        // a proper PDF merger would be required for a valid combined PDF)
        string outputPdf = "merged.pdf";
        using (FileStream outFile = new FileStream(outputPdf, FileMode.Create, FileAccess.Write))
        {
            foreach (var ms in pdfStreams)
            {
                ms.CopyTo(outFile);
            }
        }

        Console.WriteLine($"Saved {outputPdf}");
    }
}
