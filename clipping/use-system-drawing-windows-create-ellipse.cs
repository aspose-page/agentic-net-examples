// Title: Use System
// Description: Use System.Drawing on Windows to create an ellipse clipping path, draw a border around the clip, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "ClippingEllipse_outPS.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Content to be clipped: a rectangle
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // Save graphics state
            document.WriteGraphicsSave();

            // Create ellipse clipping path
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(50, 0, 200, 200));

            // Apply clipping
            document.Clip(ellipsePath);

            // Fill the rectangle (will be clipped by ellipse)
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rectPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Draw border around the ellipse
            Pen borderPen = new Pen(new SolidBrush(Color.Red), 2);
            document.SetStroke(borderPen);
            document.Draw(ellipsePath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ClippingEllipse_outPS.ps")}");
    }
}
