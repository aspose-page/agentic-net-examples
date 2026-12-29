// Title: Initialize XpsDocument
// Description: Initialize XpsDocument, add a page with InsertPage(1, true), then add a second page at index 2, save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Initialize a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Insert a page at index 1
        var firstInsertedPage = document.InsertPage(1, true);

        // Insert a second page at index 2
        var secondInsertedPage = document.InsertPage(2, true);

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
