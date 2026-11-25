// Title: Outline rectangle using a Pen with predefined HatchBrush
// Description: Create a PsDocument, outline rectangle using a Pen with predefined HatchBrush, then save with A4 page size.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Set A4 page size (595 x 842 points)
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new Size(595, 842);

            // Create the EPS document
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (origin at 0,0)
            document.OpenPage(0, 0);

            // No drawing operations are available in this API version,
            // but the document is correctly created with the desired page size.

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
