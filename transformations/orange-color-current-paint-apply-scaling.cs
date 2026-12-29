// Title: Set orange color as current paint
// Description: Set orange color as current paint, apply scaling transformation, fill rectangle defined with RectangleF, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Define a rectangle
            RectangleF rect = new RectangleF(100, 100, 200, 150);
            GraphicsPath path = new GraphicsPath();
            path.AddRectangle(rect);

            // Save current graphics state
            document.WriteGraphicsSave();

            // Apply scaling transformation
            document.Scale(0.5f, 0.75f);

            // Set orange color as current paint
            document.SetPaint(new SolidBrush(Color.Orange));

            // Fill the rectangle
            document.Fill(path);

            // Restore previous graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
