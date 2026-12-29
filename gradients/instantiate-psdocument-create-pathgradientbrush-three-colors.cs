// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, create a PathGradientBrush with three colors, fill a hexagon, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "hexagon.ps";

        var options = new PsSaveOptions();
        var document = new PsDocument(outputPath, options);

        // Define hexagon points
        float centerX = 200f;
        float centerY = 200f;
        float radius = 100f;
        PointF[] points = new PointF[6];
        for (int i = 0; i < 6; i++)
        {
            double angle = Math.PI / 3 * i - Math.PI / 2;
            points[i] = new PointF(
                centerX + radius * (float)Math.Cos(angle),
                centerY + radius * (float)Math.Sin(angle));
        }

        // Create graphics path for the hexagon
        var path = new GraphicsPath();
        path.AddPolygon(points);

        // Create PathGradientBrush with three colors
        var brush = new PathGradientBrush(path);
        var blend = new ColorBlend
        {
            Colors = new Color[] { Color.Red, Color.Green, Color.Blue },
            Positions = new float[] { 0f, 0.5f, 1f }
        };
        brush.InterpolationColors = blend;

        // Set paint and fill the hexagon
        document.SetPaint(brush);
        document.Fill(path);

        // Close page and save
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
