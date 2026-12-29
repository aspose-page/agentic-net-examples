// Title: Insert pages at indices 1
// Description: Create a new XpsDocument, insert pages at indices 1 and 2, then persist the XPS document.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-pages/
// Source: https://docs.aspose.com/page/net/merge/xps/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new XPS document (contains a default page at index 0)
            var document = new XpsDocument();

            // Insert pages at indices 1 and 2
            document.InsertPage(1, true);
            document.InsertPage(2, true);

            // Save the document
            string outputPath = "output.xps";
            document.Save(outputPath);

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
