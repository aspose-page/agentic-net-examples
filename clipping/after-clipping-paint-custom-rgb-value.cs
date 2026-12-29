// Title: After clipping
// Description: After clipping, set paint to a custom RGB value, fill a polygon within the clip, then close the page and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "ClippingPolygon_outPS.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Define clipping path (a circle)
            var clipPath = new System.Drawing.Drawing2D.GraphicsPath();
            clipPath.AddEllipse(new RectangleF(50, 50, 200, 200));
            document.Clip(clipPath);

            // Set custom RGB paint
            Color customColor = Color.FromArgb(255, 100, 150, 200);
            document.SetPaint(new SolidBrush(customColor));

            // Define polygon to fill within the clip
            var polygonPath = new System.Drawing.Drawing2D.GraphicsPath();
            PointF[] points = new PointF[]
            {
                new PointF(100, 100),
                new PointF(200, 80),
                new PointF(250, 150),
                new PointF(180, 200),
                new PointF(120, 180)
            };
            polygonPath.AddPolygon(points);
            document.Fill(polygonPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
