// Title: Use TextureBrush to fill a shape on non‑Windows platforms
// Description: Create a PS document, use TextureBrush to fill a shape on non‑Windows platforms, ensuring cross‑platform texture rendering, then close the page and s…
// Prompt: Create a PS document, use TextureBrush to fill a shape on non‑Windows platforms, ensuring cross‑platform texture rendering, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, shape, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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
        string imagePath = Path.Combine("data", "sample.bmp");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(200, 100);

            using (Bitmap image = new Bitmap(imagePath))
            {
                TextureBrush brush = new TextureBrush(image, WrapMode.Tile);
                Matrix transform = new Matrix(2, 0, 0, 1, 0, 0);
                brush.Transform = transform;
                document.SetPaint(brush);
            }

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));
            document.Fill(path);

            document.SetStroke(new Pen(Color.Red, 2));
            document.Draw(path);

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
