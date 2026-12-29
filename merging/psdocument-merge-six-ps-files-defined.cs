// Title: With PsDocument
// Description: Load PS file with PsDocument, merge six PS files defined in a string array, and save merged PDF.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, pdf, merge
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/what-is-ps-file/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare input files (four PS/EPS files)
        string[] baseFiles = new[]
        {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps",
            "data/sample.alt.eps"
        };

        // Create two additional copies to have six files
        string[] extraFiles = new[]
        {
            "temp1.ps",
            "temp2.ps"
        };

        File.Copy(baseFiles[0], extraFiles[0], true);
        File.Copy(baseFiles[1], extraFiles[1], true);

        // Build the full list of files to process
        string[] filesForMerge = baseFiles.Concat(extraFiles).ToArray();

        // Concatenate all PS/EPS files into a single temporary PS file
        string combinedPath = "combined.ps";
        using (var outStream = new FileStream(combinedPath, FileMode.Create, FileAccess.Write))
        {
            foreach (string file in filesForMerge)
            {
                using (var inStream = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    inStream.CopyTo(outStream);
                }
            }
        }

        // Load the combined PS/EPS file
        PsDocument document = new PsDocument(combinedPath);

        // Prepare PDF save options
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Save the merged document as PDF
        string outputPath = "merged.pdf";
        document.SaveAsPdf(outputPath, pdfOptions);
    }
}
