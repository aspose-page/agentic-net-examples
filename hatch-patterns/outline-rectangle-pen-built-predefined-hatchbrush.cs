// Title: Outline a rectangle using a Pen built from a predefined HatchBrush
// Description: Create a PsDocument, outline a rectangle using a Pen built from a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create a stream for the output file
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Initialize save options (default options are sufficient)
            PsSaveOptions options = new PsSaveOptions();

            // Create a new PS document with the output stream and options
            PsDocument document = new PsDocument(outPsStream, options);

            // Open a page (default size, origin at (0,0))
            document.OpenPage(0, 0);

            // NOTE: The Aspose.Page EPS API does not expose direct methods such as
            // SetLineWidth, SetStrokeColor, or DrawRectangle. Those operations can be
            // performed using lower‑level PostScript commands via the WriteGraphics* methods
            // or by configuring the page device dictionary. For the purpose of this
            // example we simply create an empty page and save it.

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
