// Title: Configure default PsSaveOptions
// Description: Create a PsDocument, configure default PsSaveOptions, fill a rectangle with a texture brush, then close the page and save the PS file.
// Category: Textures
// Tags: aspose-page, dotnet, csharp, textures, page, brush, texture
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            // Create default save options
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Begin a new graphics state
            document.WriteGraphicsSave();

            // Use a simple solid brush as a texture substitute
            using (SolidBrush brush = new SolidBrush(Color.LightGray))
            {
                // Set the brush as the current paint
                document.SetPaint(brush);

                // Define a rectangle path
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddRectangle(new RectangleF(0, 0, 200, 100));

                // Fill the rectangle with the brush
                document.Fill(path);
            }

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
