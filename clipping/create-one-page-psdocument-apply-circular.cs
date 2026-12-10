// Title: Create a one‑page PsDocument
// Description: Create a one‑page PsDocument, apply a circular clipping path, fill multiple colored squares inside, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "ClippingSquares.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Create circular clipping path
            var circlePath = new System.Drawing.Drawing2D.GraphicsPath();
            circlePath.AddEllipse(new RectangleF(50, 50, 200, 200));
            document.Clip(circlePath);

            // Define squares with different colors
            var squares = new (float X, float Y, float Size, Color Color)[]
            {
                (80, 80, 40, Color.Red),
                (140, 80, 40, Color.Green),
                (80, 140, 40, Color.Blue),
                (140, 140, 40, Color.Orange)
            };

            foreach (var sq in squares)
            {
                // Set paint color
                document.SetPaint(new SolidBrush(sq.Color));

                // Create rectangle path for the square
                var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
                rectPath.AddRectangle(new RectangleF(sq.X, sq.Y, sq.Size, sq.Size));

                // Fill the square (clipped by the circle)
                document.Fill(rectPath);
            }

            // Restore to previous graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ClippingSquares.ps")}");
    }
}
