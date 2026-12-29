// Title: Add both rectangle
// Description: Create a PS file, add both rectangle and ellipse, assign fill to one and stroke to the other, then close the page and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Rectangle with fill
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(rectPath);

            // Ellipse with stroke
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(100, 300, 200, 150));
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));
            document.Draw(ellipsePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
