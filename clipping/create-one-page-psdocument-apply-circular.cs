// Title: Create a one‑page PsDocument
// Description: Create a one‑page PsDocument, apply a circular clipping path, fill multiple colored squares inside, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

            // Create circular clipping path
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(new RectangleF(100, 100, 200, 200));

            // Save graphics state and apply clip
            document.WriteGraphicsSave();
            document.Clip(circlePath);

            // Fill multiple colored squares inside the clip
            var squares = new (RectangleF rect, Color color)[]
            {
                (new RectangleF(110, 110, 80, 80), Color.Red),
                (new RectangleF(210, 110, 80, 80), Color.Green),
                (new RectangleF(110, 210, 80, 80), Color.Blue),
                (new RectangleF(210, 210, 80, 80), Color.Yellow)
            };

            foreach (var (rect, color) in squares)
            {
                GraphicsPath squarePath = new GraphicsPath();
                squarePath.AddRectangle(rect);
                document.SetPaint(new SolidBrush(color));
                document.Fill(squarePath);
            }

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Draw the clipping circle outline
            document.SetStroke(new Pen(Color.Black, 2));
            document.Draw(circlePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
