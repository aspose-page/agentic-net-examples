// Title: With default PsSaveOptions
// Description: Build a PsDocument with default PsSaveOptions, draw a rectangle, then close the page and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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

        // Create an output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create default save options
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑paged PS document (multiPaged = false)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a graphics path for the rectangle
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Set paint (fill color) and fill the rectangle
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(rectPath);

            // Close the page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
