// Title: Set OpacityMask on a path containing a gradient fill
// Description: Load an XPS document, set OpacityMask on a path containing a gradient fill, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, gradient
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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

            // Set page size (optional)
            var page = document.Page;
            page.Width = 600;
            page.Height = 800;

            // Add a canvas to the page
            var canvas = document.AddCanvas();

            // Define a rectangle geometry
            var rect = new RectangleF(100, 100, 300, 200);
            var geometry = document.Utils.CreateRectangle(rect);

            // Add the rectangle as a path to the canvas
            var path = canvas.AddPath(geometry);

            // Create a linear gradient brush for the fill
            var gradientBrush = document.CreateLinearGradientBrush(
                new PointF(rect.Left, rect.Top),
                new PointF(rect.Right, rect.Bottom));

            // Assign the gradient brush to the path fill
            path.Fill = gradientBrush;

            // Create a semi‑transparent solid color brush to use as opacity mask
            var maskBrush = document.CreateSolidColorBrush(Color.FromArgb(128, Color.Black));

            // Set the opacity mask on the path
            path.OpacityMask = maskBrush;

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
