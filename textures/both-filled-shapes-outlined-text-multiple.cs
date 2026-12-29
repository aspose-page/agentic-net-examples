// Title: With both filled shapes and outlined text using multiple System
// Description: Generate a PS file with both filled shapes and outlined text using multiple System.Drawing.Brush subclasses.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, text, brush
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        var saveOptions = new PsSaveOptions();

        using (var stream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var document = new PsDocument(stream, saveOptions);

            // Open a page with A4 size (595x842 points)
            document.OpenPage(595f, 842f);

            // Fill a rectangle with a solid brush
            using (var solidBrush = new SolidBrush(Color.FromArgb(255, 200, 200, 255)))
            {
                document.SetPaint(solidBrush);
                using (var rectPath = new GraphicsPath())
                {
                    rectPath.AddRectangle(new RectangleF(100f, 100f, 200f, 150f));
                    document.Fill(rectPath);
                }
            }

            // Fill an ellipse with a hatch brush
            using (var hatchBrush = new HatchBrush(HatchStyle.Cross, Color.Green, Color.Yellow))
            {
                document.SetPaint(hatchBrush);
                using (var ellipsePath = new GraphicsPath())
                {
                    ellipsePath.AddEllipse(new RectangleF(350f, 100f, 200f, 150f));
                    document.Fill(ellipsePath);
                }
            }

            // Outline text with a linear gradient brush via a pen
            using (var gradientBrush = new LinearGradientBrush(
                       new PointF(0f, 0f), new PointF(200f, 0f), Color.Red, Color.Blue))
            using (var pen = new Pen(gradientBrush, 2f))
            using (var font = new Font("Arial", 48f, FontStyle.Bold))
            {
                document.SetStroke(pen);
                document.OutlineText("Hello Aspose", font, 100f, 300f);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
