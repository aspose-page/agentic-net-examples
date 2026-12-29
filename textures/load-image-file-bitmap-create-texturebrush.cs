// Title: Load an image file as bitmap
// Description: Create a PS document, load an image file as bitmap, create a TextureBrush, and fill a custom‑sized rectangle, then close the page and save the PS fil…
// Prompt: Create a PS document, load an image file as bitmap, create a TextureBrush, and fill a custom‑sized rectangle, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, image, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        string imagePath = Path.Combine("data", "sample.jpg");

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            using (Bitmap image = new Bitmap(imagePath))
            {
                TextureBrush brush = new TextureBrush(image, WrapMode.Tile);
                document.SetPaint(brush);
            }

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(50, 50, 300, 200));

            document.Fill(path);
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
