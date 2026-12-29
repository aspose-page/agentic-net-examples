// Title: Apply a translation transformation to the graphics state before painting a rectangle with 
// Description: Create a PS document, apply a translation transformation to the graphics state before painting a rectangle with a texture brush, then close the page…
// Prompt: Create a PS document, apply a translation transformation to the graphics state before painting a rectangle with a texture brush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(200, 100);

            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush brush = new TextureBrush(image, WrapMode.Tile);
                document.SetPaint(brush);
            }

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            document.Fill(path);

            Pen pen = new Pen(Color.Red, 2);
            document.SetStroke(pen);
            document.Draw(path);

            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
