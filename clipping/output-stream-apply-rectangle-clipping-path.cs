// Title: With an output stream
// Description: Create a PsDocument with an output stream, apply a rectangle clipping path, draw a filled triangle, then close the page and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (var outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Create a rectangle clipping path
            var clipPath = new System.Drawing.Drawing2D.GraphicsPath();
            clipPath.AddRectangle(new RectangleF(50, 50, 200, 200));

            // Save graphics state and apply clipping
            document.WriteGraphicsSave();
            document.Clip(clipPath);

            // Set fill color
            document.SetPaint(new SolidBrush(Color.Blue));

            // Create a triangle path
            var triangle = new System.Drawing.Drawing2D.GraphicsPath();
            triangle.StartFigure();
            triangle.AddLine(new PointF(100, 100), new PointF(150, 30));
            triangle.AddLine(new PointF(150, 30), new PointF(200, 100));
            triangle.CloseFigure();

            // Fill the triangle (clipped by rectangle)
            document.Fill(triangle);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
