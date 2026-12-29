// Title: Add a rectangle
// Description: Generate a PS document, add a rectangle, apply a stroke outline, then close the page and save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default settings
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            System.Drawing.Drawing2D.GraphicsPath rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Set the stroke (outline) for the rectangle
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));

            // Stroke (draw) the rectangle path
            document.Draw(rectPath);

            // Close the current page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
