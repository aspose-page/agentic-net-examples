// Title: Apply a circular clipping path
// Description: Create a PsDocument, apply a circular clipping path, draw a series of lines forming a grid inside, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "ClippedGrid.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Create circular clipping path
            var circlePath = new System.Drawing.Drawing2D.GraphicsPath();
            circlePath.AddEllipse(new RectangleF(50, 50, 200, 200));
            document.Clip(circlePath);

            // Set stroke for drawing grid lines
            using (Pen pen = new Pen(Color.Black, 1))
            {
                document.SetStroke(pen);

                // Build grid path
                var gridPath = new System.Drawing.Drawing2D.GraphicsPath();
                float step = 20f;
                float size = 300f;
                for (float x = 0; x <= size; x += step)
                {
                    gridPath.StartFigure();
                    gridPath.AddLine(x, 0, x, size);
                }
                for (float y = 0; y <= size; y += step)
                {
                    gridPath.StartFigure();
                    gridPath.AddLine(0, y, size, y);
                }

                // Draw the grid (will be clipped by the circle)
                document.Draw(gridPath);
            }

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Finish page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
