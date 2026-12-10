// Title: Add a transparent object using XpsPath combined with XpsPathGeometry of a star
// Description: Load an XPS document, add a transparent object using XpsPath combined with XpsPathGeometry of a star, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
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
        // Create a simple XPS document and save it as input.xps
        string inputPath = "input.xps";
        var doc = new XpsDocument();

        // Add a page and set it as the active page
        doc.AddPage(true);

        // Create a rectangle geometry and path, then add it to the active page
        var rectGeom = doc.Utils.CreateRectangle(new RectangleF(0, 0, 400, 400));
        var rectPath = doc.CreatePath(rectGeom);
        rectPath.Fill = doc.CreateSolidColorBrush(Color.LightGray);
        doc.Add(rectPath); // adds to the active page

        doc.Save(inputPath);

        // Load the existing XPS document
        var loadedDoc = new XpsDocument(inputPath);

        // Create a canvas that is automatically added to the active page
        var canvas = loadedDoc.AddCanvas();

        // Create a star-like geometry (regular pentagon) and make it semi‑transparent
        var starGeom = loadedDoc.Utils.CreateRegularInscribedNGon(5, new PointF(200, 200), 80);
        var starPath = loadedDoc.CreatePath(starGeom);
        starPath.Fill = loadedDoc.CreateSolidColorBrush(Color.FromArgb(128, Color.Red)); // 50% opacity
        starPath.Stroke = loadedDoc.CreateSolidColorBrush(Color.Black);
        starPath.StrokeThickness = 1;

        // Add the star path to the canvas
        canvas.Add(starPath);

        // Save the modified document
        string outputPath = "output.xps";
        loadedDoc.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
