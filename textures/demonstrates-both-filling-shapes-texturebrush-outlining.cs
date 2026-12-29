// Title: That demonstrates both filling shapes with TextureBrush
// Description: Generate a PS file that demonstrates both filling shapes with TextureBrush and outlining text with the same brush.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(100, 100);

            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                Matrix transform = new Matrix(2, 0, 0, 1, 0, 0);
                textureBrush.Transform = transform;
                document.SetPaint(textureBrush);
            }

            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));
            document.Fill(rectPath);

            Brush currentBrush = document.GetPaint();

            Pen redPen = new Pen(Color.Red, 2);
            document.SetStroke(redPen);
            document.Draw(rectPath);

            document.WriteGraphicsRestore();

            Font textFont = new Font("Arial", 36);
            // Fill and outline text using the same texture brush
            Pen texturePen = new Pen(currentBrush, 1);
            document.FillAndStrokeText("Texture Text", textFont, 0, 150, currentBrush, texturePen);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
