// Title: Add a rectangle with fill paint
// Description: Create a PS file, add a rectangle with fill paint, then add an ellipse with stroke outline, then close the page and save the PS file.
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
            // Create a single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with A4 size (595x842 points)
            document.OpenPage(595f, 842f);

            // Rectangle with fill
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100f, 100f, 200f, 150f));
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rectPath);

            // Ellipse with stroke
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(350f, 300f, 200f, 150f));
            document.SetStroke(new Pen(new SolidBrush(Color.Red), 3f));
            document.Draw(ellipsePath);

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
