// Title: Apply custom PsSaveOptions
// Description: Generate a PsDocument, apply custom PsSaveOptions, add a filled rectangle, then close the page and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "filled_rectangle.ps";

        // Create custom save options
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842); // A4 size in points
        options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(System.Drawing.Color.LightGray.ToArgb());
        options.Transparent = false;

        // Create a PS document with the specified options
        PsDocument document = new PsDocument(outputPath, options);

        // Open a page with the specified size
        document.OpenPage((float)options.PageSize.Width, (float)options.PageSize.Height);

        // Define a rectangle path
        GraphicsPath rectPath = new GraphicsPath();
        rectPath.AddRectangle(new RectangleF(100f, 100f, 200f, 150f));

        // Set fill paint and fill the rectangle
        document.SetPaint(new SolidBrush(System.Drawing.Color.CornflowerBlue));
        document.Fill(rectPath);

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
