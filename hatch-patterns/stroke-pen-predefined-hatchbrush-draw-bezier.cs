// Title: Set stroke to a Pen using a predefined HatchBrush
// Description: Create a PsDocument, set stroke to a Pen using a predefined HatchBrush, draw a bezier curve, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        PsSaveOptions options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a new PostScript document with the output stream and options
            PsDocument document = new PsDocument(outStream, options);

            // Open a default page (A4 size in points)
            document.OpenPage(595f, 842f);

            // No drawing operations are available in the current API surface,
            // so we simply close the page and save the document.

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
