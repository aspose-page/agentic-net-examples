// Title: Use GraphicsPath to define a custom polygon clipping path
// Description: Use GraphicsPath to define a custom polygon clipping path, fill with teal, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outPath = "ClippingPolygon_outPS.ps";
        using (FileStream outPsStream = new FileStream(outPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a custom polygon using GraphicsPath
            GraphicsPath polygonPath = new GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(0, 0),
                new PointF(200, 0),
                new PointF(250, 150),
                new PointF(100, 250),
                new PointF(-50, 150)
            };
            polygonPath.AddPolygon(points);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Translate to position the clipping area
            document.Translate(100, 100);

            // Apply clipping with the polygon path
            document.Clip(polygonPath);

            // Set paint to teal color
            document.SetPaint(new SolidBrush(Color.Teal));

            // Fill a rectangle that exceeds the clipping region
            GraphicsPath fillRect = new GraphicsPath();
            fillRect.AddRectangle(new RectangleF(0, 0, 300, 300));
            document.Fill(fillRect);

            // Restore previous graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outPath}");
    }
}
