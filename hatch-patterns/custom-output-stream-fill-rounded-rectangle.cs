// Title: With a custom output stream
// Description: Generate a PsDocument with a custom output stream, fill a rounded rectangle using a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string outputPath = "RoundedRect_outPS.ps";

        // Create output stream for PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1-page PS Document with the stream and options
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define rounded rectangle parameters
            float rectX = 100f;
            float rectY = 100f;
            float rectWidth = 300f;
            float rectHeight = 200f;
            float radius = 30f;

            // Build a GraphicsPath for the rounded rectangle
            GraphicsPath path = new GraphicsPath();

            // Top-left corner
            path.AddArc(rectX, rectY, radius * 2, radius * 2, 180, 90);
            // Top edge
            path.AddLine(rectX + radius, rectY, rectX + rectWidth - radius, rectY);
            // Top-right corner
            path.AddArc(rectX + rectWidth - radius * 2, rectY, radius * 2, radius * 2, 270, 90);
            // Right edge
            path.AddLine(rectX + rectWidth, rectY + radius, rectX + rectWidth, rectY + rectHeight - radius);
            // Bottom-right corner
            path.AddArc(rectX + rectWidth - radius * 2, rectY + rectHeight - radius * 2, radius * 2, radius * 2, 0, 90);
            // Bottom edge
            path.AddLine(rectX + rectWidth - radius, rectY + rectHeight, rectX + radius, rectY + rectHeight);
            // Bottom-left corner
            path.AddArc(rectX, rectY + rectHeight - radius * 2, radius * 2, radius * 2, 90, 90);
            // Left edge
            path.AddLine(rectX, rectY + rectHeight - radius, rectX, rectY + radius);
            path.CloseFigure();

            // Set a hatch brush as current paint
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.Wave, Color.Blue, Color.LightGray);
            document.SetPaint(hatchBrush);

            // Fill the rounded rectangle
            document.Fill(path);

            // Close the page
            document.ClosePage();

            // Save the document (writes to the stream)
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
