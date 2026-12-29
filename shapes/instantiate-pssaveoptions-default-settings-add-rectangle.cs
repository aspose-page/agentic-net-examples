// Title: Instantiate PsSaveOptions with default settings
// Description: Instantiate PsSaveOptions with default settings, add a rectangle shape, and generate the final PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default settings
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑paged PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(250, 100, 150, 100));

            // Set paint and fill the rectangle
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
