// Title: Replace System
// Description: Replace System.Drawing.Rectangle with Rectangle to set clipping bounds, draw a cyan shape, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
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
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path for clipping and drawing
            Rectangle rect = new Rectangle(0, 0, 300, 200);
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(rect);

            // Save graphics state
            document.WriteGraphicsSave();

            // Set clipping to the rectangle bounds
            document.Clip(rectPath);

            // Set cyan paint and fill the rectangle (clipped)
            document.SetPaint(new SolidBrush(Color.Cyan));
            document.Fill(rectPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Draw the rectangle outline in black for reference
            Pen pen = new Pen(Color.Black, 2);
            document.SetStroke(pen);
            document.Draw(rectPath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
