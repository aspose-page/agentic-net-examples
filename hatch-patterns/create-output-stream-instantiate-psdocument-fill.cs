// Title: Create an output stream
// Description: Create an output stream, instantiate a PsDocument, fill a rectangle with a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        string outputPath = "AddHatchPattern_outPS.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Begin a graphics state
            document.WriteGraphicsSave();

            // Optional translation
            document.Translate(20, 100);

            // Create a rectangle path
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Create a hatch brush and set it as current paint
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);
            document.SetPaint(hatchBrush);

            // Fill the rectangle with the hatch pattern
            document.Fill(path);

            // End the graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
