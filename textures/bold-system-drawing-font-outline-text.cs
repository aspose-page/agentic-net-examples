// Title: Set a bold System
// Description: Set a bold System.Drawing.Font, outline text using the texture brush, and save the PS document.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, font, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string texturePath = Path.Combine("data", "sample.bmp");

        using (Stream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(100, 100);

            using (Bitmap bitmap = new Bitmap(texturePath))
            {
                TextureBrush textureBrush = new TextureBrush(bitmap, WrapMode.Tile);
                // Optional scaling of the texture
                Matrix brushTransform = new Matrix(2, 0, 0, 2, 0, 0);
                textureBrush.Transform = brushTransform;

                document.SetPaint(textureBrush);

                string text = "Hello World";
                Font font = new Font("Arial", 48, FontStyle.Bold);

                // Fill the text with the texture brush
                document.FillText(text, font, 0, 0);

                // Outline the text using the same texture brush as a pen
                using (Pen pen = new Pen(textureBrush, 2))
                {
                    document.OutlineText(text, font, 0, 0, pen);
                }
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
