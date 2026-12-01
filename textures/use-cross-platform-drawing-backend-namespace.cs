// Title: Use the cross-platform drawing backend namespace to create a TextureBrush on non‑Windows p
// Description: Create a PS document, use the cross-platform drawing backend namespace to create a TextureBrush on non‑Windows platforms and fill a shape, then close…
// Prompt: Create a PS document, use the cross-platform drawing backend namespace to create a TextureBrush on non‑Windows platforms and fill a shape, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(100, 100);

            using (Bitmap image = new Bitmap("data/sample.png"))
            {
                TextureBrush brush = new TextureBrush(image, WrapMode.Tile);
                Matrix transform = new Matrix(2, 0, 0, 1, 0, 0);
                brush.Transform = transform;
                document.SetPaint(brush);
            }

            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));
            document.Fill(rectPath);

            document.SetStroke(new Pen(Color.Red, 2));
            document.Draw(rectPath);

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
