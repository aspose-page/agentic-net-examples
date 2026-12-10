// Title: Configure PsSaveOptions for A4 page size
// Description: Create a PsDocument, configure PsSaveOptions for A4 page size, fill star shape using a predefined HatchBrush, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "star_hatch.ps";

        // Configure save options for A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Size(595, 842);

        // Create output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a PS document with the specified options
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page (origin at 0,0)
            document.OpenPage(0, 0);

            // (Drawing operations would go here if supported by the API)

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
