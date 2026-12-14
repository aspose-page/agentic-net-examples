// Title: Load first EPS file with PsDocument
// Description: Load first EPS file with PsDocument, merge fourteen additional EPS files from a string array, and save PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, eps, pdf, merge
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        try
        {
            // Path to the first EPS file
            string firstEps = Path.Combine("data", "sample.eps");
            if (!File.Exists(firstEps))
                throw new FileNotFoundException($"File not found: {firstEps}");

            // Prepare fourteen additional EPS files
            var additionalFiles = new List<string>();
            for (int i = 0; i < 14; i++)
            {
                string source = (i % 2 == 0)
                    ? Path.Combine("data", "sample.eps")
                    : Path.Combine("data", "sample.alt.eps");
                string dest = $"temp{i + 1}.eps";
                File.Copy(source, dest, true);
                additionalFiles.Add(dest);
            }

            // Load the first EPS document
            var document = new PsDocument(firstEps);

            // Prepare PDF save options
            var pdfOptions = new PdfSaveOptions();

            // Merge the additional EPS files and save as PDF
            document.MergeToPdf("merged.pdf", additionalFiles.ToArray(), pdfOptions);

            Console.WriteLine("Saved merged.pdf");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
