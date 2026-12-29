// Title: Use Clip method to restrict drawing of a star shape within an elliptical clipping region
// Description: Use Clip method to restrict drawing of a star shape within an elliptical clipping region, then save.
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
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "ClippedStar.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create star shape
            GraphicsPath starPath = new GraphicsPath();
            PointF[] starPoints = new PointF[]
            {
                new PointF(100, 0),
                new PointF(120, 70),
                new PointF(190, 70),
                new PointF(130, 110),
                new PointF(150, 180),
                new PointF(100, 140),
                new PointF(50, 180),
                new PointF(70, 110),
                new PointF(10, 70),
                new PointF(80, 70)
            };
            starPath.AddPolygon(starPoints);

            // Save graphics state
            document.WriteGraphicsSave();

            // Create elliptical clipping region
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(50, 50, 200, 200));

            // Apply clipping
            document.Clip(ellipsePath);

            // Fill star within clipping region
            document.SetPaint(new SolidBrush(Color.Gold));
            document.Fill(starPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Draw star outline without clipping for reference
            document.SetStroke(new Pen(Color.Black, 2));
            document.Draw(starPath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ClippedStar.ps")}");
    }
}
