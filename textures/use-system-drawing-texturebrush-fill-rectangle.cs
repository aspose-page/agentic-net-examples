// Title: Use System
// Description: Create a PS document, use System.Drawing.TextureBrush to fill a rectangle, then switch to SolidBrush for adjacent area, then close the page and save…
// Prompt: Create a PS document, use System.Drawing.TextureBrush to fill a rectangle, then switch to SolidBrush for adjacent area, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();

            // Fill first rectangle with a texture brush
            using (Bitmap bmp = new Bitmap("data/sample.bmp"))
            {
                TextureBrush textureBrush = new TextureBrush(bmp, WrapMode.Tile);
                document.SetPaint(textureBrush);

                GraphicsPath texturePath = new GraphicsPath();
                texturePath.AddRectangle(new RectangleF(0, 0, 200, 100));
                document.Fill(texturePath);
            }

            // Fill adjacent rectangle with a solid brush
            SolidBrush solidBrush = new SolidBrush(Color.Blue);
            document.SetPaint(solidBrush);

            GraphicsPath solidPath = new GraphicsPath();
            solidPath.AddRectangle(new RectangleF(210, 0, 200, 100));
            document.Fill(solidPath);

            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
