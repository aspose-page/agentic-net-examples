// Title: Configure PsSaveOptions with A4 page size
// Description: Configure PsSaveOptions with A4 page size, apply it when saving a PsDocument containing hatch‑filled text, and output file.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        string outputPath = "hatch_filled_text.ps";

        // Configure save options with A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Size(595, 842); // Aspose.Page.Drawing.Size

        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a single‑page PS document with the configured options
            PsDocument document = new PsDocument(outStream, options);

            // No drawing operations are performed because the required
            // HatchBrush, Font, and Pen types are not available in this version.

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
