// Title: Configure default PsSaveOptions
// Description: Create a PsDocument, configure default PsSaveOptions, apply a rectangular clipping path, draw a diagonal line, then close the page and save the PS fi…
// Prompt: Create a PsDocument, configure default PsSaveOptions, apply a rectangular clipping path, draw a diagonal line, then close the page and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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

        // Create save options with default values
        PsSaveOptions options = new PsSaveOptions();

        // Create a PS document with a single page
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangular clipping path
            var clipPath = new System.Drawing.Drawing2D.GraphicsPath();
            clipPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // Save current graphics state
            document.WriteGraphicsSave();

            // Apply clipping
            document.Clip(clipPath);

            // Set stroke for the diagonal line
            using (Pen pen = new Pen(Color.Blue, 2))
            {
                document.SetStroke(pen);

                // Create a diagonal line path
                var linePath = new System.Drawing.Drawing2D.GraphicsPath();
                linePath.StartFigure();
                linePath.AddLine(0, 0, 300, 200);

                // Draw the line (it will be clipped by the rectangle)
                document.Draw(linePath);
            }

            // Restore previous graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
