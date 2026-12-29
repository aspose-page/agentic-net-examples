// Title: Create a one‑page PsDocument
// Description: Create a one‑page PsDocument, draw a rectangle with custom fill, then save using A4 size options.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        // Create save options with A4 size (portrait)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = PageConstants.GetSize("A4", "Portrait");

        // Create output stream for PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a one‑page PS document (not multi‑paged)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangle path
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new System.Drawing.RectangleF(100f, 100f, 200f, 150f));

            // Set custom fill paint (solid color)
            var fillBrush = new System.Drawing.SolidBrush(
                System.Drawing.Color.FromArgb(255, 0, 128, 255));
            document.SetPaint(fillBrush);

            // Fill the rectangle
            document.Fill(rectPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
