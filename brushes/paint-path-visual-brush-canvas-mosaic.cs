// Title: Paint a path with a visual brush sourced from a canvas containing mosaic paths
// Description: Create an XPS document, paint a path with a visual brush sourced from a canvas containing mosaic paths, and save XPS output.
// Category: Brushes
// Tags: aspose-page, dotnet, csharp, brushes, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Source: https://docs.aspose.com/page/net/xps/working-with-visual-brush/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new XPS document with a default page
            var document = new XpsDocument();

            // Create a canvas that will hold the mosaic pattern
            XpsCanvas mosaicCanvas = document.CreateCanvas();

            // Define mosaic cell size
            float cellSize = 20f;
            // Colors for the mosaic cells
            Color[] colors = new Color[] { Color.Red, Color.Green, Color.Blue, Color.Yellow };

            // Create a 2x2 grid of colored rectangles
            for (int row = 0; row < 2; row++)
            {
                for (int col = 0; col < 2; col++)
                {
                    float x = col * cellSize;
                    float y = row * cellSize;
                    RectangleF rect = new RectangleF(x, y, cellSize, cellSize);
                    var geometry = document.Utils.CreateRectangle(rect);
                    var path = mosaicCanvas.AddPath(geometry);
                    path.Fill = document.CreateSolidColorBrush(colors[row * 2 + col]);
                }
            }

            // Create a visual brush using the mosaic canvas
            RectangleF sourceRect = new RectangleF(0, 0, 2 * cellSize, 2 * cellSize);
            RectangleF viewboxRect = new RectangleF(0, 0, 2 * cellSize, 2 * cellSize);
            var visualBrush = document.CreateVisualBrush(mosaicCanvas, sourceRect, viewboxRect);

            // Create a larger rectangle on the page and fill it with the visual brush
            RectangleF bigRect = new RectangleF(0, 0, 200, 200);
            var bigGeometry = document.Utils.CreateRectangle(bigRect);
            var bigPath = document.AddPath(bigGeometry);
            bigPath.Fill = visualBrush;

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
