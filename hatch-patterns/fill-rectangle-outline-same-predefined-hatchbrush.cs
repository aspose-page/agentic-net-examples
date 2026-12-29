// Title: Fill a rectangle and outline it using the same predefined HatchBrush
// Description: Create a PsDocument, fill a rectangle and outline it using the same predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 150, 200, 100));

            // Create a predefined hatch brush
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);

            // Fill the rectangle with the hatch brush
            document.SetPaint(hatchBrush);
            document.Fill(rectPath);

            // Outline the rectangle using the same hatch brush
            Pen hatchPen = new Pen(hatchBrush, 3);
            document.SetStroke(hatchPen);
            document.Draw(rectPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
