// Title: Load a bitmap image file
// Description: Create a PS document, load a bitmap image file, create a TextureBrush, and fill a rectangle with the tiled pattern, then close the page and save the…
// Prompt: Create a PS document, load a bitmap image file, create a TextureBrush, and fill a rectangle with the tiled pattern, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, image, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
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
            PsSaveOptions saveOptions = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, saveOptions, false);

            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                document.SetPaint(textureBrush);
            }

            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

            document.Fill(rectPath);
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
