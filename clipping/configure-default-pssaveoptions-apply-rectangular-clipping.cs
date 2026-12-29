// Title: Configure default PsSaveOptions
// Description: Create a PsDocument, configure default PsSaveOptions, apply a rectangular clipping path, draw a diagonal line, then close the page and save the PS fi…
// Prompt: Create a PsDocument, configure default PsSaveOptions, apply a rectangular clipping path, draw a diagonal line, then close the page and save the PS file.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangular clipping path
            GraphicsPath clipPath = new GraphicsPath();
            clipPath.AddRectangle(new RectangleF(100, 100, 400, 300));
            document.Clip(clipPath);

            // Set stroke for drawing
            Pen pen = new Pen(Color.Black, 2);
            document.SetStroke(pen);

            // Draw a diagonal line inside the clipping rectangle
            GraphicsPath linePath = new GraphicsPath();
            linePath.AddLine(100, 100, 500, 400);
            document.Draw(linePath);

            // Finish page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
