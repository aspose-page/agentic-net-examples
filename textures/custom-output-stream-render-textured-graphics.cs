// Title: Using a custom output stream
// Description: Create a PsDocument using a custom output stream, render textured graphics, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
            document.Translate(200, 100);

            using (Bitmap image = new Bitmap("data/sample.bmp"))
            {
                TextureBrush brush = new TextureBrush(image, WrapMode.Tile);
                Matrix transform = new Matrix(2, 0, 0, 1, 0, 0);
                brush.Transform = transform;
                document.SetPaint(brush);
            }

            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));
            document.Fill(path);

            // Optional: retrieve current paint (if needed)
            // Brush currentPaint = document.GetPaint();

            document.SetStroke(new Pen(new SolidBrush(Color.Red), 2));
            document.Draw(path);
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
