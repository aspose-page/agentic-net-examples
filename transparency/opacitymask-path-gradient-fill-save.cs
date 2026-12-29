// Title: Set OpacityMask on a path containing a gradient fill
// Description: Load an XPS document, set OpacityMask on a path containing a gradient fill, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputPath = "output.xps";

        // Load existing XPS document
        var document = new XpsDocument(inputPath);

        // Get the active page (optional, just for reference)
        XpsPage page = document.Page;

        // Create a canvas and add it to the active page
        XpsCanvas canvas = document.AddCanvas();

        // Define a rectangle geometry
        RectangleF rect = new RectangleF(100, 100, 200, 100);
        XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

        // Add the rectangle path to the canvas
        XpsPath rectPath = canvas.AddPath(rectGeometry);

        // Create a linear gradient brush (horizontal gradient)
        XpsLinearGradientBrush gradientBrush = document.CreateLinearGradientBrush(
            new PointF(rect.Left, rect.Top),
            new PointF(rect.Right, rect.Top));

        // Assign the gradient brush as the fill of the rectangle
        rectPath.Fill = gradientBrush;

        // Set an opacity mask (using a semi‑transparent solid color brush)
        var opacityMaskBrush = document.CreateSolidColorBrush(Color.FromArgb(128, Color.White));
        rectPath.OpacityMask = opacityMaskBrush;

        // Save the modified XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
