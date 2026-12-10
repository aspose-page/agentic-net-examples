// Title: Paint a path with a visual brush sourced from a canvas containing radial-grid paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing radial-grid paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Source: https://docs.aspose.com/page/net/what-is-xps-file/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with default page
        var document = new XpsDocument();

        // Define page size
        float pageWidth = 600f;
        float pageHeight = 800f;

        // Create a canvas that will hold the radial grid (not added to the page)
        XpsCanvas gridCanvas = document.CreateCanvas();

        // Create a solid color brush for grid lines
        XpsSolidColorBrush gridBrush = document.CreateSolidColorBrush(Color.Gray);

        // Add concentric circles to the grid canvas
        PointF center = new PointF(pageWidth / 2f, pageHeight / 2f);
        float[] radii = { 100f, 200f, 300f };
        foreach (float r in radii)
        {
            var circleGeom = document.Utils.CreateEllipse(center, r, r);
            var circlePath = document.CreatePath(circleGeom);
            circlePath.Stroke = gridBrush;
            circlePath.StrokeThickness = 0.5f;
            gridCanvas.Add(circlePath);
        }

        // Add radial lines to the grid canvas
        int lineCount = 12;
        for (int i = 0; i < lineCount; i++)
        {
            float angle = (float)(i * 2 * Math.PI / lineCount);
            float x = center.X + (float)Math.Cos(angle) * radii[radii.Length - 1];
            float y = center.Y + (float)Math.Sin(angle) * radii[radii.Length - 1];
            var lineGeom = document.Utils.CreateCircularSegment(center, radii[radii.Length - 1], angle, angle);
            var linePath = document.CreatePath(lineGeom);
            linePath.Stroke = gridBrush;
            linePath.StrokeThickness = 0.5f;
            gridCanvas.Add(linePath);
        }

        // Create a visual brush using the grid canvas
        var viewbox = new RectangleF(0, 0, pageWidth, pageHeight);
        var viewport = new RectangleF(0, 0, pageWidth, pageHeight);
        XpsVisualBrush visualBrush = document.CreateVisualBrush(gridCanvas, viewbox, viewport);

        // Create a rectangle that covers the whole page and fill it with the visual brush
        var rectGeom = document.Utils.CreateRectangle(new RectangleF(0, 0, pageWidth, pageHeight));
        var rectPath = document.CreatePath(rectGeom);
        rectPath.Fill = visualBrush;

        // Add the rectangle to the page's canvas
        XpsCanvas pageCanvas = document.AddCanvas();
        pageCanvas.Add(rectPath);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
