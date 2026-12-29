// Title: Apply graphics state translation to position multiple textured rectangles at different coo
// Description: Create a PS document, apply graphics state translation to position multiple textured rectangles at different coordinates within the same page, then c…
// Prompt: Create a PS document, apply graphics state translation to position multiple textured rectangles at different coordinates within the same page, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // single-page document
            PsDocument document = new PsDocument(outStream, options, false);

            // First textured rectangle at (100, 100)
            document.WriteGraphicsSave();
            document.Translate(100, 100);
            using (Bitmap bmp = new Bitmap("data/sample.bmp"))
            {
                TextureBrush brush = new TextureBrush(bmp, WrapMode.Tile);
                document.SetPaint(brush);
                GraphicsPath rect = new GraphicsPath();
                rect.AddRectangle(new RectangleF(0, 0, 200, 100));
                document.Fill(rect);
            }
            document.WriteGraphicsRestore();

            // Second textured rectangle at (350, 200)
            document.WriteGraphicsSave();
            document.Translate(350, 200);
            using (Bitmap bmp = new Bitmap("data/sample.bmp"))
            {
                TextureBrush brush = new TextureBrush(bmp, WrapMode.Tile);
                document.SetPaint(brush);
                GraphicsPath rect = new GraphicsPath();
                rect.AddRectangle(new RectangleF(0, 0, 150, 150));
                document.Fill(rect);
            }
            document.WriteGraphicsRestore();

            // Third textured rectangle at (200, 400)
            document.WriteGraphicsSave();
            document.Translate(200, 400);
            using (Bitmap bmp = new Bitmap("data/sample.bmp"))
            {
                TextureBrush brush = new TextureBrush(bmp, WrapMode.Tile);
                document.SetPaint(brush);
                GraphicsPath rect = new GraphicsPath();
                rect.AddRectangle(new RectangleF(0, 0, 250, 80));
                document.Fill(rect);
            }
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
