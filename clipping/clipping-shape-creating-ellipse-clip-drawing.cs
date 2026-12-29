// Title: Demonstrate clipping by shape by creating an ellipse clip
// Description: Demonstrate clipping by shape by creating an ellipse clip, drawing intersecting lines inside, and saving the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "clipping_ellipse.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Create an ellipse clipping path
            GraphicsPath ellipseClip = new GraphicsPath();
            ellipseClip.AddEllipse(new RectangleF(100, 100, 200, 150));
            document.Clip(ellipseClip);

            // Set stroke for intersecting lines
            Pen linePen = new Pen(Color.Red, 2);
            document.SetStroke(linePen);

            // Create intersecting lines
            GraphicsPath lines = new GraphicsPath();
            lines.AddLine(new PointF(50, 50), new PointF(350, 250));
            lines.AddLine(new PointF(50, 250), new PointF(350, 50));
            document.Draw(lines);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Draw ellipse outline to show clipping region
            Pen outlinePen = new Pen(Color.Blue, 1);
            document.SetStroke(outlinePen);
            GraphicsPath ellipseOutline = new GraphicsPath();
            ellipseOutline.AddEllipse(new RectangleF(100, 100, 200, 150));
            document.Draw(ellipseOutline);

            // Finish page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("clipping_ellipse.ps")}");
    }
}
