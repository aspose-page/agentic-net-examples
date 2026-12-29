// Title: Create a rectangle
// Description: Create a PS document, create a rectangle, fill it using a PathGradientBrush, and then outline the same area with a texture pattern, then close the pa…
// Prompt: Create a PS document, create a rectangle, fill it using a PathGradientBrush, and then outline the same area with a texture pattern, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, texture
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            float offsetX = 100f;
            float offsetY = 100f;
            float width = 200f;
            float height = 150f;
            RectangleF rect = new RectangleF(offsetX, offsetY, width, height);

            // Create rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(rect);

            // Create and set PathGradientBrush for filling
            GraphicsPath brushPath = new GraphicsPath();
            brushPath.AddRectangle(rect);
            PathGradientBrush gradientBrush = new PathGradientBrush(brushPath);
            gradientBrush.CenterColor = Color.Yellow;
            gradientBrush.SurroundColors = new Color[] { Color.Blue };
            document.SetPaint(gradientBrush);
            document.Fill(rectPath);

            // Outline with texture pattern
            using (Bitmap textureImage = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(textureImage, WrapMode.Tile);
                Pen texturePen = new Pen(textureBrush, 3);
                document.SetStroke(texturePen);
                document.Draw(rectPath);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
