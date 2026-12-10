// Title: Demonstrate clipping by shape by creating an ellipse clip
// Description: Demonstrate clipping by shape by creating an ellipse clip, drawing intersecting lines inside, and saving the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "ClippingEllipse_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Translate to position the ellipse
            document.Translate(100, 100);

            // Create ellipse clipping path
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(0, 0, 200, 150));

            // Apply clipping by the ellipse
            document.Clip(ellipsePath);

            // Set stroke for intersecting lines
            Pen linePen = new Pen(Color.Black, 1);
            document.SetStroke(linePen);

            // Create intersecting lines
            GraphicsPath linesPath = new GraphicsPath();
            linesPath.AddLine(-50, -50, 250, 200); // diagonal
            linesPath.AddLine(-50, 200, 250, -50); // opposite diagonal
            linesPath.AddLine(100, -50, 100, 250); // vertical
            linesPath.AddLine(-50, 75, 250, 75);   // horizontal

            // Draw the lines (they will be clipped by the ellipse)
            document.Draw(linesPath);

            // Restore to previous graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Draw the ellipse outline to visualize the clipping region
            document.SetStroke(new Pen(Color.Red, 2));
            document.Draw(ellipsePath);

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
