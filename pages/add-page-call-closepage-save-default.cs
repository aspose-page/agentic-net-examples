// Title: Add a page
// Description: Create a new PsDocument, add a page, call ClosePage(), and save using default PsSaveOptions.
// Category: Pages
// Tags: aspose-page, dotnet, csharp, pages, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create default save options
        PsSaveOptions options = new PsSaveOptions();

        // Create a new PostScript document
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page (default size)
        document.OpenPage();

        // Close the page
        document.ClosePage();

        // Save the document
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
