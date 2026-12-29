// Title: That contains a rectangle filled with a texture brush
// Description: Generate a PS document that contains a rectangle filled with a texture brush and bold text outlined similarly.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Begin graphics state and position
            document.WriteGraphicsSave();
            document.Translate(100, 100);

            // Create texture brush from sample bitmap
            using (Bitmap bitmap = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(bitmap, WrapMode.Tile);
                // Scale texture in X direction
                Matrix texTransform = new Matrix(2, 0, 0, 1, 0, 0);
                textureBrush.Transform = texTransform;

                // Set texture as current paint
                document.SetPaint(textureBrush);

                // Define rectangle geometry
                GraphicsPath rectPath = new GraphicsPath();
                rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill rectangle with texture
                document.Fill(rectPath);

                // Outline rectangle with red pen
                using (Pen redPen = new Pen(Color.Red, 2))
                {
                    document.SetStroke(redPen);
                    document.Draw(rectPath);
                }

                // Restore graphics state
                document.WriteGraphicsRestore();

                // Prepare bold font
                using (Font font = new Font("Arial", 48, FontStyle.Bold))
                {
                    // Fill text with the same texture brush
                    document.FillText("Sample", font, 100, 250, textureBrush);

                    // Outline text with a pen that uses the texture brush
                    using (Pen texturePen = new Pen(textureBrush, 2))
                    {
                        document.OutlineText("Sample", font, 100, 250, texturePen);
                    }
                }
            }

            // Finish page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
