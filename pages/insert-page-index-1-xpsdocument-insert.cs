// Title: Insert a page at index 1 in XpsDocument
// Description: Insert a page at index 1 in XpsDocument, then insert another page at the same index, and save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new empty XPS document (contains a default first page)
        var document = new XpsDocument();

        // Insert a new page at index 1 (after the existing first page)
        var firstInsertedPage = document.InsertPage(1, false);

        // Insert another new page at the same index 1 (before the page inserted above)
        var secondInsertedPage = document.InsertPage(1, false);

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
