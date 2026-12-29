// Title: Draw a 0‑to‑90° sector with red stroke
// Description: Create XpsDocument, draw a 0‑to‑90° sector with red stroke, fill with 30% opacity green brush, and save sectorOpacity.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        string outputPath = "sectorOpacity.xps";

        // Create an empty XPS document with a default page
        XpsDocument document = new XpsDocument();

        // Define the sector (pie slice) geometry: center at (100,100), radius 100, from 0° to 90°
        PointF center = new PointF(100f, 100f);
        float radius = 100f;
        float startAngle = 0f;
        float endAngle = 90f;
        var geometry = document.Utils.CreatePieSlice(center, radius, startAngle, endAngle);

        // Add the path to the active page
        var path = document.AddPath(geometry);

        // Create a semi‑transparent green fill (30% opacity) and a solid red stroke
        var fillBrush = document.CreateSolidColorBrush(Color.FromArgb(77, 0, 255, 0)); // 77 ≈ 30% of 255
        var strokeBrush = document.CreateSolidColorBrush(Color.Red);

        // Apply fill, stroke and stroke thickness
        path.Fill = fillBrush;
        path.Stroke = strokeBrush;
        path.StrokeThickness = 2f;

        // Save the XPS document
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
