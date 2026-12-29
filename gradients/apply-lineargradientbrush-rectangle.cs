// Title: Apply a LinearGradientBrush to a rectangle
// Description: Create a PsDocument, apply a LinearGradientBrush to a rectangle, and save the PS file.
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

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create PS document writing to a file stream
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // The third parameter disables automatic page closing (as in examples)
            PsDocument document = new PsDocument(outPsStream, options, false);

            float offsetX = 50f;
            float offsetY = 100f;
            float width = 200f;
            float height = 100f;

            // Define rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(offsetX, offsetY, width, height));

            // Create linear gradient brush (red to blue)
            LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.Red,
                Color.Blue,
                0f);

            // Transform brush to position it over the rectangle
            Matrix brushTransform = new Matrix(width, 0, 0, height, offsetX, offsetY);
            brush.Transform = brushTransform;

            // Apply brush as paint and fill the rectangle
            document.SetPaint(brush);
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
