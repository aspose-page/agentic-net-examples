// Title: Assign clipping path using a shape derived from a rectangle
// Description: Assign clipping path using a shape derived from a rectangle, render overlapping circles, and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "ClippingCircles.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Save graphics state
            document.WriteGraphicsSave();

            // Translate to position
            document.Translate(100, 100);

            // Create a circular clipping path from a rectangle
            var clipCircle = new System.Drawing.Drawing2D.GraphicsPath();
            clipCircle.AddEllipse(new RectangleF(50, 0, 200, 200));

            // Apply clipping
            document.Clip(clipCircle);

            // Draw overlapping circles inside the clipped area
            var circle1 = new System.Drawing.Drawing2D.GraphicsPath();
            circle1.AddEllipse(new RectangleF(0, 0, 150, 150));
            document.SetPaint(new SolidBrush(Color.Green));
            document.Fill(circle1);

            var circle2 = new System.Drawing.Drawing2D.GraphicsPath();
            circle2.AddEllipse(new RectangleF(75, 0, 150, 150));
            document.SetPaint(new SolidBrush(Color.Yellow));
            document.Fill(circle2);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Translate to a new position to draw the same circles without clipping
            document.Translate(100, 100);

            // Set stroke for outlines
            var outlinePen = new Pen(Color.Black, 2);
            document.SetStroke(outlinePen);

            // Draw the circles' outlines
            document.Draw(circle1);
            document.Draw(circle2);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
