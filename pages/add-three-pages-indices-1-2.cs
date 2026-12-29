// Title: Add three pages at indices 1
// Description: Build an XpsDocument, add three pages at indices 1, 2, and 3 using InsertPage, and save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Create a new XPS document (contains a default page)
        var document = new XpsDocument();

        // Insert three pages at indices 1, 2, and 3
        document.InsertPage(1, false);
        document.InsertPage(2, false);
        document.InsertPage(3, false);

        // Save the document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
