// Title: Convert PostScript files to a PDF document
// Description: Convert PostScript files to a PDF document, providing an array of file paths and using default page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, postscript, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/ps/
// Source: https://docs.aspose.com/page/net/convert/ps-to-pdf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Array of PostScript file paths to be merged
        string[] psFiles = new string[]
        {
            "data/sample.ps",
            "data/sample.alt.ps",
            "data/sample.eps"
        };

        // Verify that the first file exists
        if (!File.Exists(psFiles[0]))
            throw new FileNotFoundException($"File not found: {psFiles[0]}");

        // Prepare the list of additional files (excluding the first one)
        string[] otherFiles = new string[psFiles.Length - 1];
        Array.Copy(psFiles, 1, otherFiles, 0, otherFiles.Length);

        // Load the first PostScript document
        PsDocument document = new PsDocument(psFiles[0]);

        // Define output PDF path
        string outputPdf = "merged.pdf";

        // Use default PDF save options (default page size)
        PdfSaveOptions options = new PdfSaveOptions();

        // Merge the documents and save as PDF
        document.MergeToPdf(outputPdf, otherFiles, options);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
