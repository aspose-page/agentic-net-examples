// Title: Draw a heart graphics path using a Pen built from a predefined HatchBrush
// Description: Create a PsDocument, draw a heart graphics path using a Pen built from a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "heart.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Create heart shape path
            var heart = new System.Drawing.Drawing2D.GraphicsPath();
            heart.StartFigure();
            heart.AddBezier(new PointF(50, 15), new PointF(35, 0), new PointF(0, 0), new PointF(0, 30));
            heart.AddBezier(new PointF(0, 30), new PointF(0, 55), new PointF(25, 80), new PointF(50, 100));
            heart.AddBezier(new PointF(50, 100), new PointF(75, 80), new PointF(100, 55), new PointF(100, 30));
            heart.AddBezier(new PointF(100, 30), new PointF(100, 0), new PointF(65, 0), new PointF(50, 15));
            heart.CloseFigure();

            // Create hatch brush and pen
            var hatchBrush = new System.Drawing.Drawing2D.HatchBrush(System.Drawing.Drawing2D.HatchStyle.Cross, Color.Red, Color.White);
            var pen = new Pen(hatchBrush, 5);

            // Set stroke and draw the heart
            document.SetStroke(pen);
            document.Draw(heart);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("heart.ps")}");
    }
}
