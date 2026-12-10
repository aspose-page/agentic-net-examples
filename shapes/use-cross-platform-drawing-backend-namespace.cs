// Title: Use the cross-platform drawing backend namespace to draw a rectangle with custom fill colo
// Description: Use the cross-platform drawing backend namespace to draw a rectangle with custom fill color and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Verified: compiled and executed successfully (licensed)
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Define rectangle geometry
            var rect = new RectangleF(100, 100, 200, 150);
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(rect);

            // Set fill color
            var fillBrush = new SolidBrush(Color.FromArgb(255, 0, 128, 0));
            document.SetPaint(fillBrush);

            // Fill the rectangle
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
