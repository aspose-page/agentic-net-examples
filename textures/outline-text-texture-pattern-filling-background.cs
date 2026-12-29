// Title: Outline text with a texture pattern while filling the background rectangle using a LinearG
// Description: Create a PS document, outline text with a texture pattern while filling the background rectangle using a LinearGradientBrush, then close the page and…
// Prompt: Create a PS document, outline text with a texture pattern while filling the background rectangle using a LinearGradientBrush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, page, texture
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

            // Begin graphics state
            document.WriteGraphicsSave();

            // Define rectangle parameters
            float rectX = 100f;
            float rectY = 100f;
            float rectWidth = 300f;
            float rectHeight = 150f;

            // Create linear gradient brush for rectangle fill
            RectangleF rectBounds = new RectangleF(0, 0, rectWidth, rectHeight);
            LinearGradientBrush gradientBrush = new LinearGradientBrush(
                rectBounds,
                Color.FromArgb(200, Color.Blue),
                Color.FromArgb(50, Color.LightGreen),
                LinearGradientMode.Horizontal);

            // Transform brush to rectangle position
            Matrix brushTransform = new Matrix(rectWidth, 0, 0, rectHeight, rectX, rectY);
            gradientBrush.Transform = brushTransform;

            // Set paint to gradient brush
            document.SetPaint(gradientBrush);

            // Create rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(rectX, rectY, rectWidth, rectHeight));

            // Fill rectangle
            document.Fill(rectPath);

            // Prepare texture brush for outlining text
            using (Bitmap textureBitmap = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(textureBitmap, WrapMode.Tile);
                // Optional scaling of texture
                Matrix texTransform = new Matrix(1, 0, 0, 1, 0, 0);
                textureBrush.Transform = texTransform;

                // Create font
                Font font = new Font("Arial", 72, FontStyle.Bold);

                // Outline text with texture brush
                Pen texturePen = new Pen(textureBrush, 5);
                document.OutlineText("Sample Text", font, 120f, 300f, texturePen);
            }

            // End graphics state
            document.WriteGraphicsRestore();

            // Close page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
