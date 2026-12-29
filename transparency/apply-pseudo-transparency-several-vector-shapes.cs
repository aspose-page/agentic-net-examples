// Title: Apply pseudo‑transparency to several vector shapes
// Description: Create a PS document, apply pseudo‑transparency to several vector shapes, close the page, and save the PS file.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "pseudo_transparency.ps";
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Opaque gradient rectangle
            var opaquePath = new System.Drawing.Drawing2D.GraphicsPath();
            opaquePath.AddRectangle(new RectangleF(50, 100, 200, 100));
            var opaqueBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new RectangleF(0, 0, 200, 100),
                Color.FromArgb(0, 0, 0),
                Color.FromArgb(40, 128, 70),
                0f);
            var opaqueTransform = new System.Drawing.Drawing2D.Matrix(200, 0, 0, 100, 50, 100);
            opaqueBrush.Transform = opaqueTransform;
            var opaqueGradient = new GradientBrush(opaqueBrush);
            opaqueGradient.WrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
            document.SetPaint(opaqueGradient);
            document.Fill(opaquePath);

            // Translucent gradient rectangle (pseudo‑transparency)
            float offsetX = 350f;
            float offsetY = 100f;
            float width = 200f;
            float height = 100f;
            var translucentPath = new System.Drawing.Drawing2D.GraphicsPath();
            translucentPath.AddRectangle(new RectangleF(offsetX, offsetY, width, height));
            var translucentBrush = new System.Drawing.Drawing2D.LinearGradientBrush(
                new RectangleF(0, 0, width, height),
                Color.FromArgb(150, 0, 0, 0),
                Color.FromArgb(50, 40, 128, 70),
                0f);
            var translucentTransform = new System.Drawing.Drawing2D.Matrix(width, 0, 0, height, offsetX, offsetY);
            translucentBrush.Transform = translucentTransform;
            var translucentGradient = new GradientBrush(translucentBrush);
            translucentGradient.WrapMode = System.Drawing.Drawing2D.WrapMode.Clamp;
            document.SetPaint(translucentGradient);
            document.Fill(translucentPath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
