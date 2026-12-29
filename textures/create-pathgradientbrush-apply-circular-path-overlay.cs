// Title: Create a PathGradientBrush
// Description: Create a PS document, create a PathGradientBrush, apply it to a circular path, and overlay a texture‑filled rectangle, then close the page and save t…
// Prompt: Create a PS document, create a PathGradientBrush, apply it to a circular path, and overlay a texture‑filled rectangle, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Create a circular path
            float offsetX = 100f;
            float offsetY = 100f;
            float diameter = 200f;
            RectangleF circleBounds = new RectangleF(offsetX, offsetY, diameter, diameter);
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(circleBounds);

            // Create a PathGradientBrush for the circle
            GraphicsPath brushRect = new GraphicsPath();
            brushRect.AddRectangle(new RectangleF(0, 0, diameter, diameter));
            PathGradientBrush gradBrush = new PathGradientBrush(brushRect);
            gradBrush.CenterColor = Color.Red;
            gradBrush.SurroundColors = new Color[] { Color.Blue };
            Matrix gradTransform = new Matrix(diameter, 0, 0, diameter, offsetX, offsetY);
            gradBrush.Transform = gradTransform;

            document.SetPaint(gradBrush);
            document.Fill(circlePath);

            // Overlay a texture‑filled rectangle
            using (Bitmap texBmp = new Bitmap("data/sample.bmp"))
            {
                TextureBrush texBrush = new TextureBrush(texBmp, WrapMode.Tile);
                // Optional transform (identity here)
                texBrush.Transform = new Matrix();

                document.SetPaint(texBrush);

                RectangleF texRect = new RectangleF(350f, 100f, 200f, 150f);
                GraphicsPath texPath = new GraphicsPath();
                texPath.AddRectangle(texRect);
                document.Fill(texPath);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
