// Title: Fill rectangle using predefined HatchBrush
// Description: Create a PsDocument, fill rectangle using predefined HatchBrush, then apply PsSaveOptions with A4 page size and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        PsSaveOptions options = new PsSaveOptions();
        options.PageSize = new Aspose.Page.Drawing.Size(595, 842); // A4 size in points

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsDocument document = new PsDocument(outStream, options, false);

            // Create a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Set hatch brush as paint and fill the rectangle
            document.SetPaint(new HatchBrush(HatchStyle.Cross, System.Drawing.Color.Blue, System.Drawing.Color.Yellow));
            document.Fill(path);

            // Close the page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
