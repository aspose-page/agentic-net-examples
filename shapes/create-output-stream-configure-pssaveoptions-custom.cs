// Title: Create an output stream
// Description: Create an output stream, configure PsSaveOptions with custom settings, add a rectangle, and save file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "output.ps";

        // Create an output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Configure save options with custom settings
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(595, 842); // A4 size in points
            options.Transparent = true;
            options.BackgroundColor = Aspose.Page.Drawing.Color.FromArgb(Color.White.ToArgb());
            options.EmbedFonts = true;
            options.EmbedFontsAs = "Subset";

            // Create a 1‑paged PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Set paint (fill color) and fill the rectangle
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
