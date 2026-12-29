// Title: Configure PsSaveOptions for A4 page size
// Description: Configure PsSaveOptions for A4 page size, then create a PsDocument and save the textured rectangle.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "textured_rectangle.ps";
        string texturePath = Path.Combine("data", "sample.bmp");

        // Configure save options for A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create output stream and PS document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // multipaged = false (single page)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open the page (size taken from options)
            document.OpenPage();

            // Create texture brush from bitmap
            using (Bitmap bitmap = new Bitmap(texturePath))
            using (TextureBrush textureBrush = new TextureBrush(bitmap, WrapMode.Tile))
            {
                // Scale texture in X direction
                Matrix transform = new Matrix(2f, 0f, 0f, 1f, 0f, 0f);
                textureBrush.Transform = transform;

                // Set brush as current paint
                document.SetPaint(textureBrush);

                // Define rectangle path
                using (GraphicsPath rectPath = new GraphicsPath())
                {
                    rectPath.AddRectangle(new RectangleF(100f, 100f, 300f, 200f));

                    // Fill rectangle with texture
                    document.Fill(rectPath);

                    // Set red stroke and outline rectangle
                    using (Pen redPen = new Pen(System.Drawing.Color.Red, 2f))
                    {
                        document.SetStroke(redPen);
                        document.Draw(rectPath);
                    }
                }
            }

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
