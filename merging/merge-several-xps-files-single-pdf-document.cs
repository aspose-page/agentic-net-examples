// Title: Merge several XPS files into a single PDF document while specifying a custom page size in 
// Description: Merge several XPS files into a single PDF document while specifying a custom page size in PdfSaveOptions.
// Category: Merging
// Tags: aspose-page, dotnet, csharp, merging, xps, pdf, merge, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        // Prepare file paths
        string input1 = "input1.xps";
        string input2 = "input2.xps";
        string outputPdf = "merged.pdf";

        // Create first XPS document
        var doc1 = new XpsDocument();
        doc1.Page.Width = 600;
        doc1.Page.Height = 800;
        doc1.Save(input1);

        // Create second XPS document
        var doc2 = new XpsDocument();
        doc2.Page.Width = 600;
        doc2.Page.Height = 800;
        doc2.Save(input2);

        // Load the first document as the base for merging
        var baseDoc = new XpsDocument(input1);

        // Files to merge with the base document
        string[] filesToMerge = new string[] { input2 };

        // Configure PDF save options with a custom page size
        var pdfOptions = new PdfSaveOptions();
        pdfOptions.Size = new Size(600, 800); // width, height in points

        // Merge XPS files and save as PDF
        baseDoc.MergeToPdf(filesToMerge, outputPdf, pdfOptions);

        Console.WriteLine($"Saved {outputPdf}");
    }
}
