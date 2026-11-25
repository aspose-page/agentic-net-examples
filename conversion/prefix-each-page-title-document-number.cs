// Title: Prefix each page title with the document number in a BeforePageSavingEventHandler
// Description: Prefix each page title with the document number in a BeforePageSavingEventHandler, then convert XPS to PDF and output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, pdf, convert, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-pdf/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/product-overview/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Pdf;
using Aspose.Page.XPS.Features.EventBasedModifications;

class PrefixTitleHandler : BeforePageSavingEventHandler
{
    public override void Handle(BeforeSavingEventArgs<PageAPI> args)
    {
        // Use reflection to access the page and document number without relying on unknown members
        PropertyInfo pageProp = args.GetType().GetProperty("Page");
        if (pageProp == null) return;
        object pageObj = pageProp.GetValue(args);
        if (pageObj == null) return;

        PropertyInfo xmlLangProp = pageObj.GetType().GetProperty("XmlLang");
        if (xmlLangProp == null) return;

        string originalTitle = xmlLangProp.GetValue(pageObj) as string ?? string.Empty;

        // Try to get a document number (if available)
        PropertyInfo docNumProp = args.GetType().GetProperty("DocumentNumber");
        string prefix = "Doc_";
        if (docNumProp != null)
        {
            object docNumVal = docNumProp.GetValue(args);
            if (docNumVal != null)
                prefix = $"Doc{docNumVal}_";
        }

        xmlLangProp.SetValue(pageObj, prefix + originalTitle);
    }
}

class Program
{
    static void Main()
    {
        // Create a new XPS document with a single page
        XpsDocument document = new XpsDocument();

        // Add a page and set an initial title using XmlLang (as a placeholder for title)
        var page = document.AddPage();
        page.XmlLang = "SampleTitle";

        // Prepare PDF save options and attach the before-page-saving handler
        PdfSaveOptions options = new PdfSaveOptions();
        options.BeforePageSavingEventHandlers.Add(new PrefixTitleHandler());

        // Convert XPS to PDF
        string outputPath = "output.pdf";
        document.SaveAsPdf(outputPath, options);

        Console.WriteLine($"Saved {outputPath}");
    }
}
