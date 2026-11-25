// Title: Render text using a LinearGradientBrush and outline it with a texture pattern
// Description: Render text using a LinearGradientBrush and outline it with a texture pattern, then save the document.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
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

            // Gradient brush for filling the text
            float textWidth = 300f;
            float textHeight = 100f;
            using (System.Drawing.Drawing2D.LinearGradientBrush gradientBrush =
                new System.Drawing.Drawing2D.LinearGradientBrush(
                    new RectangleF(0, 0, textWidth, textHeight),
                    Color.Blue,
                    Color.Red,
                    System.Drawing.Drawing2D.LinearGradientMode.Horizontal))
            {
                // Hatch brush to simulate a texture pattern for outlining
                using (System.Drawing.Drawing2D.HatchBrush hatchBrush =
                    new System.Drawing.Drawing2D.HatchBrush(
                        System.Drawing.Drawing2D.HatchStyle.DiagonalCross,
                        Color.Black,
                        Color.Transparent))
                {
                    using (Pen texturePen = new Pen(hatchBrush, 3))
                    {
                        using (Font font = new Font("Arial", 72, FontStyle.Bold))
                        {
                            document.FillAndStrokeText("Hello", font, 100, 200, gradientBrush, texturePen);
                        }
                    }
                }
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
