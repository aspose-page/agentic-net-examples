// Title: Set XpsTileMode
// Description: Create a new XPS document, set XpsTileMode.Tile, configure XpsMatrix for skew, add image via XpsPath, and save.
// Category: Images
// Tags: aspose-page, dotnet, csharp, images, xps, image
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        var document = new XpsDocument();
        var canvas = document.AddCanvas();

        var rect = new RectangleF(0, 0, 200, 200);
        var brush = document.CreateImageBrush("data/sample.png", rect, rect);
        brush.TileMode = XpsTileMode.Tile;

        var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
        matrix.Skew(20, 0);
        brush.Transform = matrix;

        var geometry = document.Utils.CreateRectangle(rect);
        var path = document.CreatePath(geometry);
        path.Fill = brush;

        canvas.Add(path);

        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
