// Title: Create a fresh XpsDocument
// Description: Create a fresh XpsDocument, add a page with InsertPage, then add another page with true flag, save.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();

        // Add a document container (false = not a fixed document sequence)
        document.AddDocument(false);

        // Add the first page with the flag set to false
        var page0 = document.AddPage(false);

        // Add the second page with the flag set to true
        var page1 = document.AddPage(true);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
