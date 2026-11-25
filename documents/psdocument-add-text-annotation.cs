// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, add a text annotation, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        // Create save options (default format is EPS)
        var saveOptions = new PsSaveOptions();

        // Initialize EPS document with the output path and options
        var document = new PsDocument(outputPath, saveOptions);

        // Set page size (width, height) in points
        document.SetPageSize(600, 800);

        // Open a new page at the origin
        document.OpenPage(0, 0);

        // Define a font for the text annotation
        var font = new Font("Helvetica", 12);

        // Add a text annotation using ClipText (adds the text to the document)
        document.ClipText("Hello EPS", font, 100, 100);

        // Close the page and save the EPS file
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
