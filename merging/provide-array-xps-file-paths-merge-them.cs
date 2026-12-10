// Title: Provide an array of XPS file paths
// Description: Provide an array of XPS file paths and merge them into a PDF document with custom page size.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/merge/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;

class Program
{
    static void Main()
    {
        // Create sample XPS files
        string basePath = "base.xps";
        string doc1Path = "doc1.xps";
        string doc2Path = "doc2.xps";

        CreateEmptyXps(basePath, 600f, 800f); // custom page size
        CreateEmptyXps(doc1Path, 500f, 700f);
        CreateEmptyXps(doc2Path, 400f, 600f);

        // Files to merge (excluding the base document)
        string[] filesToMerge = new string[] { doc1Path, doc2Path };

        // Load the base XPS document
        XpsDocument baseDoc = new XpsDocument(basePath);

        // Prepare PDF save options (customize as needed)
        PdfSaveOptions pdfOptions = new PdfSaveOptions();

        // Merge XPS files into a single PDF
        string outputPdf = "merged.pdf";
        baseDoc.MergeToPdf(filesToMerge, outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }

    static void CreateEmptyXps(string path, float width, float height)
    {
        XpsDocument doc = new XpsDocument();
        // Add a page with the specified size
        doc.AddPage(width, height, false);
        // Save the XPS document
        doc.Save(path);
    }
}
