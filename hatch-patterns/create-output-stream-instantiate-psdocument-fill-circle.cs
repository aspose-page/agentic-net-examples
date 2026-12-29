// Title: Create an output stream
// Description: Create an output stream, instantiate a PsDocument, fill a circle using a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // Create a single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Open a page with desired size (width, height)
            document.OpenPage(600f, 800f);

            // Create a circular path
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(new RectangleF(200f, 200f, 200f, 200f));

            // Define a hatch brush
            HatchBrush hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);

            // Set the brush as current paint and fill the circle
            document.SetPaint(hatchBrush);
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
