// Title: Fill a rectangle with a linear gradient brush
// Description: Create a PsDocument, fill a rectangle with a linear gradient brush, set as current stroke, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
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
        string outputPath = "gradient_output.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options);

            float offsetX = 100f;
            float offsetY = 100f;
            float width = 300f;
            float height = 150f;

            // Create rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(offsetX, offsetY, width, height));

            // Create linear gradient brush
            LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.FromArgb(255, 255, 0, 0),   // start color (red)
                Color.FromArgb(255, 0, 0, 255),   // end color (blue)
                0f);

            // Position the brush over the rectangle
            Matrix brushTransform = new Matrix(width, 0, 0, height, offsetX, offsetY);
            brush.Transform = brushTransform;

            // Set paint to gradient brush and fill rectangle
            document.SetPaint(brush);
            document.Fill(path);

            // Set current stroke to the same gradient brush
            using (Pen pen = new Pen(brush, 5f))
            {
                document.SetStroke(pen);
            }

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("gradient_output.ps")}");
    }
}
