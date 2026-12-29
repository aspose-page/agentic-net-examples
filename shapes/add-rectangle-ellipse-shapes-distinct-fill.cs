// Title: Add rectangle
// Description: Create PsDocument, add rectangle and ellipse shapes with distinct fill and stroke settings, then save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a 1‑paged PS document (the third argument disables appending)
            PsDocument document = new PsDocument(outStream, options, false);

            // Rectangle with fill and stroke
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(rectPath);
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));
            document.Draw(rectPath);

            // Ellipse with fill and stroke
            var ellipsePath = new System.Drawing.Drawing2D.GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(350, 100, 200, 150));
            document.SetPaint(new SolidBrush(Color.LightBlue));
            document.Fill(ellipsePath);
            document.SetStroke(new Pen(new SolidBrush(Color.Green), 2));
            document.Draw(ellipsePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
