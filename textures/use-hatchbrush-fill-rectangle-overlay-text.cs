// Title: Use a HatchBrush to fill a rectangle
// Description: Create a PS document, use a HatchBrush to fill a rectangle, then overlay text outlined with a texture brush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, page, brush, texture
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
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

            // Rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 300, 150));

            // Fill rectangle with hatch brush
            using (HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow))
            {
                document.SetPaint(hatchBrush);
                document.Fill(rectPath);
            }

            // Outline text with a texture brush
            using (Bitmap texBitmap = new Bitmap("data/sample.bmp"))
            using (TextureBrush texBrush = new TextureBrush(texBitmap, WrapMode.Tile))
            using (Pen texPen = new Pen(texBrush, 4))
            using (Font font = new Font("Arial", 48, FontStyle.Bold))
            {
                document.OutlineText("Sample", font, 120, 200, texPen);
            }

            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save(); // saves to the stream provided in the constructor
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
