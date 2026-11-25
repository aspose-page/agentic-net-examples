// Title: Set orange color as current paint
// Description: Set orange color as current paint, apply scaling transformation, fill rectangle defined with RectangleF, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply scaling transformation
            document.Scale(0.5f, 0.75f);

            // Set orange color as current paint
            document.SetPaint(new SolidBrush(Color.Orange));

            // Define rectangle and fill it
            System.Drawing.Drawing2D.GraphicsPath path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(100, 100, 200, 150));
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
