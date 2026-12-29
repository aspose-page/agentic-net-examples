// Title: Load a bitmap
// Description: Create a PS document, load a bitmap, create a TextureBrush, apply a translation, and render multiple tiled rectangles on one page, then close the pag…
// Prompt: Create a PS document, load a bitmap, create a TextureBrush, apply a translation, and render multiple tiled rectangles on one page, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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

            document.WriteGraphicsSave();
            document.Translate(50, 50);

            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush brush = new TextureBrush(image, WrapMode.Tile);
                // optional transform (identity here)
                brush.Transform = new Matrix();
                document.SetPaint(brush);
            }

            for (int i = 0; i < 4; i++)
            {
                float x = i * 120f;
                float y = 0f;
                RectangleF rect = new RectangleF(x, y, 100f, 80f);
                GraphicsPath path = new GraphicsPath();
                path.AddRectangle(rect);

                document.Fill(path);
                document.SetStroke(new Pen(Color.Red, 2));
                document.Draw(path);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
