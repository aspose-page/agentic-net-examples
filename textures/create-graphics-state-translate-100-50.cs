// Title: Create a new graphics state
// Description: Create a PS document, create a new graphics state, translate it to (100,50), and render a textured rectangle, then close the page and save the PS fil…
// Prompt: Create a PS document, create a new graphics state, translate it to (100,50), and render a textured rectangle, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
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
            // Create default save options
            PsSaveOptions options = new PsSaveOptions();

            // Create a one‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Translate the origin to (100, 50)
            document.Translate(100f, 50f);

            // Create a hatch brush to simulate a texture pattern
            using (var hatchBrush = new System.Drawing.Drawing2D.HatchBrush(
                       System.Drawing.Drawing2D.HatchStyle.Cross,
                       Color.LightGray,
                       Color.White))
            {
                // Set the hatch brush as the current paint
                document.SetPaint(hatchBrush);

                // Create a rectangle path
                var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
                rectPath.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill the rectangle with the hatch brush
                document.Fill(rectPath);
            }

            // Restore the previous graphics state
            document.WriteGraphicsRestore();

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
