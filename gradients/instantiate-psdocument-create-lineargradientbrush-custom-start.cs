// Title: Instantiate a PsDocument
// Description: Instantiate a PsDocument, create a LinearGradientBrush with custom start and end colors, fill ellipse, save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, saveOptions);

            // Define ellipse bounds
            float x = 100f;
            float y = 100f;
            float width = 200f;
            float height = 150f;

            // Create a graphics path for the ellipse
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(x, y, width, height);

            // Create a linear gradient brush with custom colors
            RectangleF brushRect = new RectangleF(0, 0, width, height);
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                brushRect,
                Color.FromArgb(255, 255, 0, 0),   // start color (red)
                Color.FromArgb(255, 0, 0, 255),   // end color (blue)
                0f);

            // Position the brush to match the ellipse location
            Matrix brushTransform = new Matrix(width, 0, 0, height, x, y);
            gradientBrush.Transform = brushTransform;

            // Set the brush as current paint and fill the ellipse
            document.SetPaint(gradientBrush);
            document.Fill(ellipsePath);

            // Finish the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
