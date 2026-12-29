// Title: Configure PsSaveOptions with default settings
// Description: Create a PS document, configure PsSaveOptions with default settings, then render a rectangle and text using texture patterns, then close the page and…
// Prompt: Create a PS document, configure PsSaveOptions with default settings, then render a rectangle and text using texture patterns, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, page, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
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
        string outputPath = "output_texture.ps";
        try
        {
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                // Create save options with default settings
                PsSaveOptions options = new PsSaveOptions();

                // Create a single-page PS document
                PsDocument document = new PsDocument(outPsStream, options, false);

                // Save current graphics state
                document.WriteGraphicsSave();

                // Translate to a convenient origin (optional)
                document.Translate(100, 100);

                // Load texture image
                using (Bitmap textureImage = new Bitmap("data/sample.bmp"))
                {
                    // Create texture brush with tiling
                    TextureBrush textureBrush = new TextureBrush(textureImage, WrapMode.Tile);

                    // Apply scaling transform to the brush
                    Matrix brushTransform = new Matrix(2, 0, 0, 1, 0, 0);
                    textureBrush.Transform = brushTransform;

                    // Set texture brush as current paint
                    document.SetPaint(textureBrush);
                }

                // Create rectangle path
                GraphicsPath rectPath = new GraphicsPath();
                rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill rectangle with texture
                document.Fill(rectPath);

                // Set red stroke for rectangle outline
                using (Pen redPen = new Pen(Color.Red, 2))
                {
                    document.SetStroke(redPen);
                    document.Draw(rectPath);
                }

                // Restore previous graphics state
                document.WriteGraphicsRestore();

                // Prepare font
                using (Font font = new Font("Arial", 36, FontStyle.Bold))
                {
                    // Fill and stroke text using texture brush for fill and black pen for stroke
                    using (Bitmap textureImage = new Bitmap("data/sample.bmp"))
                    {
                        TextureBrush textBrush = new TextureBrush(textureImage, WrapMode.Tile);
                        using (Pen blackPen = new Pen(Color.Black, 1))
                        {
                            document.FillAndStrokeText("Hello", font, 250, 150, textBrush, blackPen);
                        }
                    }

                    // Outline text with a texture brush pen
                    using (Bitmap textureImage = new Bitmap("data/sample.bmp"))
                    {
                        TextureBrush outlineBrush = new TextureBrush(textureImage, WrapMode.Tile);
                        using (Pen outlinePen = new Pen(outlineBrush, 3))
                        {
                            document.OutlineText("World", font, 250, 200, outlinePen);
                        }
                    }
                }

                // Close the page and save the document
                document.ClosePage();
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
