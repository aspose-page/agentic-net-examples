// Title: Load an image as a bitmap
// Description: Create a PS document, load an image as a bitmap, create a TextureBrush, and use it to outline large text, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, image, text, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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

            string imagePath = Path.Combine("data", "sample.bmp");
            using (Bitmap image = new Bitmap(imagePath))
            {
                TextureBrush textureBrush = new TextureBrush(image, WrapMode.Tile);
                Pen outlinePen = new Pen(textureBrush, 5);
                Font font = new Font("Arial", 72, FontStyle.Bold);
                document.OutlineText("Sample Text", font, 100, 300, outlinePen);
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
