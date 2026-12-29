// Title: Use System
// Description: Use System.Drawing to define an ellipse GraphicsPath, set it as clipping, draw a filled arc, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "ClippedArc_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define ellipse clipping path
            GraphicsPath ellipseClip = new GraphicsPath();
            ellipseClip.AddEllipse(new RectangleF(100, 100, 300, 300));

            // Save current graphics state
            document.WriteGraphicsSave();

            // Apply clipping with the ellipse
            document.Clip(ellipseClip);

            // Set paint for filling
            document.SetPaint(new SolidBrush(Color.Red));

            // Define an arc path (sector)
            GraphicsPath arcPath = new GraphicsPath();
            arcPath.AddArc(new RectangleF(150, 150, 200, 200), 0, 270);
            arcPath.CloseFigure();

            // Fill the arc (subject to clipping)
            document.Fill(arcPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Optionally draw the ellipse outline
            document.SetStroke(new Pen(Color.Black, 2));
            document.Draw(ellipseClip);

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
