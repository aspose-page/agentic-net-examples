// Title: Insert a second page at index 2 in the XpsDocument using InsertPage
// Description: Insert a second page at index 2 in the XpsDocument using InsertPage, then save the result.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;
using System.Drawing;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        XpsDocument document = new XpsDocument();

        // Add a second page so that index 2 is a valid insertion point
        document.AddPage(true);

        // Insert a new page at index 2 (zero‑based)
        document.InsertPage(2, true);

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
