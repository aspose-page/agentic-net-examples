// Title: Outline text with a gradient pen derived from a PathGradientBrush
// Description: Create a PsDocument, outline text with a gradient pen derived from a PathGradientBrush, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, text, gradient
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "gradient_out.ps";

        // Create save options (default)
        PsSaveOptions options = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize PsDocument with the stream and options
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page with arbitrary size
            document.OpenPage(600f, 800f);

            // Define a rectangle that will serve as the bounds for the PathGradientBrush
            RectangleF rect = new RectangleF(100f, 200f, 300f, 100f);
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(rect);

            // Create a PathGradientBrush based on the rectangle path
            PathGradientBrush gradientBrush = new PathGradientBrush(rectPath);
            // Optionally set colors (center and surrounding)
            gradientBrush.CenterColor = Color.Yellow;
            gradientBrush.SurroundColors = new Color[] { Color.Red, Color.Blue, Color.Green, Color.Orange };

            // Create a Pen using the gradient brush
            Pen gradientPen = new Pen(gradientBrush, 5f);

            // Set the pen as the current stroke
            document.SetStroke(gradientPen);

            // Outline the text with the gradient pen
            using (Font font = new Font("Arial", 48f, FontStyle.Bold))
            {
                document.OutlineText("Hello, World!", font, 120f, 250f);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
