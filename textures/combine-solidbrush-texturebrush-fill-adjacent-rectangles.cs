// Title: Combine SolidBrush
// Description: Combine SolidBrush and TextureBrush to fill adjacent rectangles with different fill patterns in one PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options);

            // Solid color rectangle
            SolidBrush solidBrush = new SolidBrush(Color.Blue);
            document.SetPaint(solidBrush);
            GraphicsPath leftRect = new GraphicsPath();
            leftRect.AddRectangle(new RectangleF(0, 0, 200, 150));
            document.Fill(leftRect);
            document.SetStroke(new Pen(Color.Black, 1));
            document.Draw(leftRect);

            // Texture rectangle
            using (Bitmap textureBitmap = new Bitmap(Path.Combine("data", "sample.png")))
            {
                TextureBrush textureBrush = new TextureBrush(textureBitmap, WrapMode.Tile);
                // Optional scaling of the texture
                Matrix texTransform = new Matrix(0.5f, 0, 0, 0.5f, 0, 0);
                textureBrush.Transform = texTransform;

                document.SetPaint(textureBrush);
                GraphicsPath rightRect = new GraphicsPath();
                rightRect.AddRectangle(new RectangleF(210, 0, 200, 150));
                document.Fill(rightRect);
                document.SetStroke(new Pen(Color.Black, 1));
                document.Draw(rightRect);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
