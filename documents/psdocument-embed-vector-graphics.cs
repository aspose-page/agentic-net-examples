// Title: Using PsDocument
// Description: Create an EPS document using PsDocument, embed vector graphics, and save the EPS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/merge/eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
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

        // Initialize EPS document (single‑page)
        var document = new PsDocument(outputPath, saveOptions, false);

        // Open a page of size 500x500 points
        document.OpenPage(500, 500);

        // Clip drawing area to a rectangle
        document.ClipRectangle(new RectangleF(50, 50, 400, 400));

        // Draw a filled rectangle (default black)
        document.FillRect(100, 100, 300, 200);

        // Draw another rectangle
        document.FillRect(150, 150, 200, 100);

        // Close the page and save the EPS file
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
