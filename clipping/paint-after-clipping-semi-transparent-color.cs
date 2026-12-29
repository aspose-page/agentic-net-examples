// Title: Set paint after clipping to a semi‑transparent color
// Description: Set paint after clipping to a semi‑transparent color, draw overlapping rectangles, and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string outputPath = "ClippingTransparent.ps";
        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            // Rectangle path
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // Save graphics state
            document.WriteGraphicsSave();

            // Translate
            document.Translate(100, 100);

            // Circle clipping path
            var circlePath = new System.Drawing.Drawing2D.GraphicsPath();
            circlePath.AddEllipse(new RectangleF(50, 0, 200, 200));

            // Apply clipping
            document.Clip(circlePath);

            // Semi‑transparent paint (50% blue)
            var semiBrush = new SolidBrush(Color.FromArgb(128, 0, 0, 255));
            document.SetPaint(semiBrush);

            // Fill rectangle within clipping region
            document.Fill(rectPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Translate for overlapping rectangle
            document.Translate(100, 100);

            // Opaque red paint for the overlapping rectangle
            var redBrush = new SolidBrush(Color.Red);
            document.SetPaint(redBrush);

            // Draw (fill) the overlapping rectangle without clipping
            document.Fill(rectPath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
