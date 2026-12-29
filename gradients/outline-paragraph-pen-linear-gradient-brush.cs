// Title: Outline a paragraph using a Pen with a linear gradient brush
// Description: Generate a PsDocument, outline a paragraph using a Pen with a linear gradient brush, and save.
// Category: Gradients
// Tags: aspose-page, dotnet, csharp, gradients, gradient, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options (default A4 size)
        PsSaveOptions saveOptions = new PsSaveOptions();

        // Create output stream for the PostScript document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Initialize PsDocument with the output stream and options
            PsDocument document = new PsDocument(outStream, saveOptions);

            // Open a page (origin at 0,0)
            document.OpenPage(0, 0);

            // Define rectangle bounds for the gradient
            float rectX = 100;
            float rectY = 200;
            float rectWidth = 300;
            float rectHeight = 100;
            RectangleF rect = new RectangleF(0, 0, rectWidth, rectHeight);

            // Create a linear gradient brush (horizontal gradient)
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                rect,
                Color.FromArgb(255, 0, 0, 255),   // Blue
                Color.FromArgb(255, 0, 255, 0),   // Green
                LinearGradientMode.Horizontal);

            // Transform the brush to the desired position
            Matrix brushTransform = new Matrix(rectWidth, 0, 0, rectHeight, rectX, rectY);
            gradientBrush.Transform = brushTransform;

            // Create a pen with the gradient brush
            Pen gradientPen = new Pen(gradientBrush, 5);

            // Set the pen as the current stroke
            document.SetStroke(gradientPen);

            // Define a font for the paragraph
            Font font = new Font("Arial", 48, FontStyle.Bold);

            // Outline a paragraph (simple text) using the gradient pen
            string paragraph = "Hello Aspose!";
            document.OutlineText(paragraph, font, rectX, rectY + rectHeight + 50);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
