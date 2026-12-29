// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, use a LinearGradientBrush to fill a rounded rectangle, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string outputPath = "output.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Rounded rectangle parameters
            float x = 100f;
            float y = 100f;
            float width = 200f;
            float height = 100f;
            float radius = 20f;

            // Build rounded rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddArc(x, y, radius * 2, radius * 2, 180, 90);
            path.AddLine(x + radius, y, x + width - radius, y);
            path.AddArc(x + width - radius * 2, y, radius * 2, radius * 2, 270, 90);
            path.AddLine(x + width, y + radius, x + width, y + height - radius);
            path.AddArc(x + width - radius * 2, y + height - radius * 2, radius * 2, radius * 2, 0, 90);
            path.AddLine(x + width - radius, y + height, x + radius, y + height);
            path.AddArc(x, y + height - radius * 2, radius * 2, radius * 2, 90, 90);
            path.AddLine(x, y + height - radius, x, y + radius);
            path.CloseFigure();

            // Linear gradient brush
            LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.Red,
                Color.Blue,
                0f);

            // Transform brush to rectangle position
            Matrix brushTransform = new Matrix(width, 0, 0, height, x, y);
            brush.Transform = brushTransform;

            // Apply brush and fill shape
            document.SetPaint(brush);
            document.Fill(path);

            // Finish page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
