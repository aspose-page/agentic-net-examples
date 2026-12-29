// Title: Apply shape clipping
// Description: Apply shape clipping, then render a series of concentric squares with alternating colors, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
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
        string outputPath = "ClippedSquares.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(100, 100);

            var circlePath = new System.Drawing.Drawing2D.GraphicsPath();
            circlePath.AddEllipse(new RectangleF(0, 0, 300, 300));
            document.Clip(circlePath);

            int squareCount = 6;
            float sizeStep = 40f;
            float startSize = 300f;
            Color[] colors = new Color[] { Color.Red, Color.Blue };
            for (int i = 0; i < squareCount; i++)
            {
                float size = startSize - i * sizeStep;
                float offset = (startSize - size) / 2f;
                var squarePath = new System.Drawing.Drawing2D.GraphicsPath();
                squarePath.AddRectangle(new RectangleF(offset, offset, size, size));

                using (var brush = new SolidBrush(colors[i % colors.Length]))
                {
                    document.SetPaint(brush);
                    document.Fill(squarePath);
                }
            }

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ClippedSquares.ps")}");
    }
}
