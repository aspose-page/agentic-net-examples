// Title: Draw a line with a Pen using a gradient brush
// Description: Create a PsDocument, draw a line with a Pen using a gradient brush, then save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "gradient_line.ps";

        // Create save options (default A4 size)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with desired size
            document.OpenPage(600f, 400f);

            // Define a linear gradient brush (horizontal gradient)
            RectangleF brushBounds = new RectangleF(0, 0, 600, 400);
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                brushBounds,
                Color.Blue,
                Color.Red,
                LinearGradientMode.Horizontal);

            // Create a pen that uses the gradient brush
            using (Pen gradientPen = new Pen(gradientBrush, 5f))
            {
                // Set the pen as the current stroke
                document.SetStroke(gradientPen);

                // Create a path representing a line
                GraphicsPath linePath = new GraphicsPath();
                linePath.AddLine(100f, 200f, 500f, 200f);

                // Draw the line
                document.Draw(linePath);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
