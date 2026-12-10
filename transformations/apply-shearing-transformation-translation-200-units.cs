// Title: Apply shearing transformation
// Description: Apply shearing transformation, then translation of 200 units down, fill rectangle, restore graphics state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a simple rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 150, 80));

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply shearing
            document.Shear(0.1f, 0.2f);

            // Translate 200 units down
            document.Translate(0, 200);

            // Set paint color
            document.SetPaint(new SolidBrush(Color.Pink));

            // Fill the rectangle
            document.Fill(path);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
