// Title: Create a text object
// Description: Create a text object, fill the text using a predefined HatchBrush, add it to a PsDocument, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Verified: compiled and executed successfully (licensed)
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
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a font for the text
            Font font = new Font("Arial", 96, FontStyle.Bold);

            // Create a hatch brush to fill the text
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);

            // Fill the text with the hatch brush
            document.FillText("ABC", font, 200, 300, hatchBrush);

            // Close the page and finalize the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
