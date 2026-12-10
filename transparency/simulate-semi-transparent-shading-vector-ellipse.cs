// Title: Simulate semi‑transparent shading on a vector ellipse using pseudo‑transparency
// Description: Create a PS document, simulate semi‑transparent shading on a vector ellipse using pseudo‑transparency, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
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
        string outputPath = "pseudo_transparency_ellipse.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            document.WriteGraphicsSave();

            float x = 100f;
            float y = 100f;
            float width = 300f;
            float height = 200f;

            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(x, y, width, height);

            LinearGradientBrush brush = new LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.FromArgb(150, 0, 120, 200),
                Color.FromArgb(150, 0, 200, 120),
                LinearGradientMode.Horizontal);

            Matrix brushTransform = new Matrix(width, 0, 0, height, x, y);
            brush.Transform = brushTransform;

            document.SetPaint(brush);
            document.Fill(path);

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
