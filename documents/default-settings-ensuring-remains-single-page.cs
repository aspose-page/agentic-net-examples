// Title: Using default settings
// Description: Generate an EPS document using default settings, ensuring it remains single‑page, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        // Create save options and set format to EPS
        var saveOptions = new PsSaveOptions();
        saveOptions.SaveFormat = PsSaveFormat.EPS;

        // Create a new EPS document with the specified options
        var document = new PsDocument(outputPath, saveOptions);

        // Open a single page (default size)
        document.OpenPage(0, 0);
        // No drawing operations are required; the page will be empty

        // Close the page
        document.ClosePage();

        // Save the document to the specified path
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
