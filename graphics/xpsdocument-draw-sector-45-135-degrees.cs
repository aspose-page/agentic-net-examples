// Title: XpsDocument
// Description: XpsDocument, draw a sector from 45 to 135 degrees with stroke, overlay a black segment, and save sectorWithSegment.xps.
// Category: Graphics
// Tags: aspose-page, dotnet, csharp, graphics, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();
        var page = document.AddPage();
        page.Width = 400;
        page.Height = 400;

        // Define center and radius for the sector
        PointF center = new PointF(200f, 200f);
        float radius = 100f;
        float startAngle = 45f;
        float sweepAngle = 90f; // 45 to 135 degrees

        // Create sector geometry
        var sectorGeometry = document.Utils.CreateCircularSegment(center, radius, startAngle, sweepAngle);
        var sectorPath = document.AddPath(sectorGeometry);
        sectorPath.Stroke = document.CreateSolidColorBrush(Color.Red);
        sectorPath.StrokeThickness = 2f;

        // Overlay a black segment (thin wedge approximating a line) at 90 degrees
        var lineGeometry = document.Utils.CreateCircularSegment(center, radius, 90f, 1f);
        var linePath = document.AddPath(lineGeometry);
        linePath.Stroke = document.CreateSolidColorBrush(Color.Black);
        linePath.StrokeThickness = 2f;

        // Save the XPS document
        string outputPath = "sectorWithSegment.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
