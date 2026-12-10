// Title: Create a one‑page PsDocument
// Description: Create a one‑page PsDocument, apply an elliptical clipping path from a rectangle, fill blue inside, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (licensed)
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
        string outputPath = "ClippingEllipse.ps";

        // Create save options with default values
        PsSaveOptions options = new PsSaveOptions();

        // Create a one‑page PS document
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options, false);

            // Rectangle that will be filled (and clipped)
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // Save current graphics state
            document.WriteGraphicsSave();

            // Create an elliptical clipping path from the same rectangle
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(0, 0, 300, 200));
            document.Clip(ellipsePath);

            // Set paint to blue and fill the rectangle (clipped by ellipse)
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rectPath);

            // Restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
