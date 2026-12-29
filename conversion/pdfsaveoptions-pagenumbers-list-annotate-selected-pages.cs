// Title: Set PdfSaveOptions
// Description: Set PdfSaveOptions.PageNumbers to a list and annotate selected pages with a label using a BeforePageSavingEventHandler, then generate PDF.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, pdf
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/product-overview/
// Source: https://docs.aspose.com/page/net/what-is-pdf-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class Stamp : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        PageAPI page = args.ElementAPI;
        // Add a footer label with page number
        var glyphs = page.AddGlyphs("Arial", 14, FontStyle.Regular, 40, page.Height - 30,
            $"Page {args.OutputPageNumber}");
        glyphs.Fill = page.CreateSolidColorBrush(Color.DarkBlue);
    }
}

class Program
{
    static void Main()
    {
        // Input XPS file (two-page sample)
        string inputPath = "data/sample.xps";
        // Output PDF file
        string outputPath = "output.pdf";

        // Create PDF save options
        var options = new PdfSaveOptions();
        // Save only the first page (example)
        options.PageNumbers = new int[] { 1 };
        // Register the page-saving handler to add page numbers
        options.BeforePageSavingEventHandlers.Add(new Stamp());

        // Load the XPS document and save as PDF with the options
        var document = new XpsDocument(inputPath);
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
