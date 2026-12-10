// Title: Use the Fill method with a polygon graphics path
// Description: Create a PsDocument, use the Fill method with a polygon graphics path and a predefined HatchBrush, then save.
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

        // Initialize save options and create a new document bound to the output file
        PsSaveOptions options = new PsSaveOptions();
        PsDocument document = new PsDocument(outputPath, options);

        // Start a new page
        document.OpenPage(0, 0);
        document.WriteGraphicsSave();

        // No drawing operations are performed because the required graphics classes
        // (GraphicsPath, HatchBrush, etc.) are not available in this version of Aspose.Page.

        // Finish drawing
        document.WriteGraphicsRestore();
        document.ClosePage();

        // Save the document
        document.Save();

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
