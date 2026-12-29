// Title: Create a text object
// Description: Create a text object, fill the text using a predefined HatchBrush, add it to a PsDocument, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a font
            using (Font font = new Font("Arial", 72, FontStyle.Bold))
            {
                // Create a hatch brush
                HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);

                // Fill the text with the hatch brush
                document.FillText("Hatched Text", font, 100, 200, hatchBrush);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
