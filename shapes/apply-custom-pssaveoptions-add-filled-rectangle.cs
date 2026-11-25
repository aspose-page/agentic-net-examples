// Title: Apply custom PsSaveOptions
// Description: Generate a PsDocument, apply custom PsSaveOptions, add a filled rectangle, then close the page and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
using System;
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
            // Create default save options
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangle path
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new System.Drawing.RectangleF(100, 100, 200, 150));

            // Set fill paint and fill the rectangle
            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Orange));
            document.Fill(rectPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
