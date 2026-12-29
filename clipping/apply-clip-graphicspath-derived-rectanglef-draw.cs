// Title: Apply Clip to a GraphicsPath derived from a RectangleF
// Description: Apply Clip to a GraphicsPath derived from a RectangleF, then draw intersecting lines across the clip, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string outputPath = "ClippingLines_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path to be used as clipping region
            System.Drawing.RectangleF clipRect = new System.Drawing.RectangleF(0, 0, 300, 200);
            var clipPath = new System.Drawing.Drawing2D.GraphicsPath();
            clipPath.AddRectangle(clipRect);

            // Save graphics state and apply clipping
            document.WriteGraphicsSave();
            document.Clip(clipPath);

            // Create intersecting lines across the clipped area
            var linesPath = new System.Drawing.Drawing2D.GraphicsPath();
            linesPath.StartFigure();
            linesPath.AddLine(0, 0, clipRect.Width, clipRect.Height);
            linesPath.StartFigure();
            linesPath.AddLine(0, clipRect.Height, clipRect.Width, 0);
            linesPath.StartFigure();
            linesPath.AddLine(clipRect.Width / 2, 0, clipRect.Width / 2, clipRect.Height);
            linesPath.StartFigure();
            linesPath.AddLine(0, clipRect.Height / 2, clipRect.Width, clipRect.Height / 2);

            // Set stroke style and draw the lines (they will be clipped)
            document.SetStroke(new Pen(Color.Red, 2));
            document.Draw(linesPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ClippingLines_outPS.ps")}");
    }
}
