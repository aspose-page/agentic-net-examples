// Title: Set the stroke in a PsDocument to a Pen with a predefined HatchBrush
// Description: Set the stroke in a PsDocument to a Pen with a predefined HatchBrush, draw a rectangle, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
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
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page (origin at 0,0)
            document.OpenPage(0, 0);

            // Define a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Create a HatchBrush and a Pen that uses it
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen pen = new Pen(hatchBrush, 3);

            // Set the pen as current stroke and draw the rectangle outline
            document.SetStroke(pen);
            document.Draw(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
