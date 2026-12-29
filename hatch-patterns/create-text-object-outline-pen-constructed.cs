// Title: Create a text object
// Description: Create a text object, outline it with Pen constructed from a predefined HatchBrush, add to PsDocument, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Create output stream for the PS document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outStream, saveOptions, false);

            // Open a page with arbitrary size
            document.OpenPage(600, 800);

            // Define a font for the text
            using (Font font = new Font("Arial", 48, FontStyle.Bold))
            {
                // Create a hatch brush and a pen based on it
                HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.White);
                Pen hatchPen = new Pen(hatchBrush, 4);

                // Outline the text using the hatch pen
                document.OutlineText("Sample Text", font, 100, 300, hatchPen);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
