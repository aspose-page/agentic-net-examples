// Title: Fill a custom star-shaped graphics path using a predefined HatchBrush
// Description: Create a PsDocument, fill a custom star-shaped graphics path using a predefined HatchBrush, then save.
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
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "star_hatch.ps";

        var options = new PsSaveOptions();

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var document = new PsDocument(outStream, options, false);

            // Define star points with manual translation
            float offsetX = 200f;
            float offsetY = 300f;
            System.Drawing.PointF[] points = new System.Drawing.PointF[]
            {
                new System.Drawing.PointF(offsetX + 0,   offsetY - 50),
                new System.Drawing.PointF(offsetX + 14,  offsetY - 20),
                new System.Drawing.PointF(offsetX + 47,  offsetY - 15),
                new System.Drawing.PointF(offsetX + 23,  offsetY + 7),
                new System.Drawing.PointF(offsetX + 29,  offsetY + 40),
                new System.Drawing.PointF(offsetX + 0,   offsetY + 25),
                new System.Drawing.PointF(offsetX - 29,  offsetY + 40),
                new System.Drawing.PointF(offsetX - 23,  offsetY + 7),
                new System.Drawing.PointF(offsetX - 47,  offsetY - 15),
                new System.Drawing.PointF(offsetX - 14,  offsetY - 20)
            };

            var starPath = new System.Drawing.Drawing2D.GraphicsPath();
            starPath.AddPolygon(points);

            // Set a hatch brush as current paint and fill the star
            using (var hatchBrush = new System.Drawing.Drawing2D.HatchBrush(
                System.Drawing.Drawing2D.HatchStyle.DiagonalCross,
                System.Drawing.Color.Blue,
                System.Drawing.Color.Yellow))
            {
                document.SetPaint(hatchBrush);
                document.Fill(starPath);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
