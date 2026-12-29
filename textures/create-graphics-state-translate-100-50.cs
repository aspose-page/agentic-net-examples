// Title: Create a new graphics state
// Description: Create a PS document, create a new graphics state, translate it to (100,50), and render a textured rectangle, then close the page and save the PS fil…
// Prompt: Create a PS document, create a new graphics state, translate it to (100,50), and render a textured rectangle, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
            document.Translate(100, 50);

            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                document.SetPaint(textureBrush);
            }

            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));
            document.Fill(rectPath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
