// Title: Add a rectangle with fill paint
// Description: Create a PS file, add a rectangle with fill paint, then add an ellipse with stroke outline, then close the page and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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

            // Add a filled rectangle
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rectPath);

            // Add an ellipse with stroke outline
            var ellipsePath = new System.Drawing.Drawing2D.GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(100, 300, 200, 150));
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));
            document.Draw(ellipsePath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
