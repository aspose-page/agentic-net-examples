// Title: Render text using a LinearGradientBrush and outline it with a texture pattern
// Description: Render text using a LinearGradientBrush and outline it with a texture pattern, then save the document.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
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

        // Create save options (default A4)
        PsSaveOptions options = new PsSaveOptions();

        // Create PS document with a single page
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options);

            // Define a linear gradient brush for filling the text
            float textWidth = 300f;
            float textHeight = 100f;
            RectangleF gradientRect = new RectangleF(0, 0, textWidth, textHeight);
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                gradientRect,
                Color.FromArgb(255, 0, 120, 215), // start color
                Color.FromArgb(255, 255, 200, 0), // end color
                LinearGradientMode.Horizontal);

            // Load texture image for outlining
            using (Bitmap textureImage = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(textureImage, WrapMode.Tile);
                // Optional: scale texture if needed
                Matrix texTransform = new Matrix(0.5f, 0, 0, 0.5f, 0, 0);
                textureBrush.Transform = texTransform;

                // Create a pen that uses the texture brush
                Pen texturePen = new Pen(textureBrush, 4);

                // Create font
                using (Font font = new Font("Arial", 72, FontStyle.Bold))
                {
                    // Fill text with gradient and outline with texture
                    document.FillAndStrokeText("Gradient", font, 100, 300, gradientBrush, texturePen);
                }
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
