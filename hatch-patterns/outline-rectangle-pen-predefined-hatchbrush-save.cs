// Title: Outline rectangle using a Pen with predefined HatchBrush
// Description: Create a PsDocument, outline rectangle using a Pen with predefined HatchBrush, then save with A4 page size.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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

        // Create save options with A4 page size (595x842 points)
        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842);

        // Create output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100f, 100f, 200f, 150f));

            // Create a hatch brush and a pen using it
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.Cross, Color.Black, Color.White);
            Pen hatchPen = new Pen(hatchBrush, 2f);

            // Set the pen as current stroke and draw the rectangle outline
            document.SetStroke(hatchPen);
            document.Draw(rectPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
