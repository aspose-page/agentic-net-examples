// Title: Apply shearing transformation within saved graphics state
// Description: Apply shearing transformation within saved graphics state, fill rectangle using RectangleF, restore graphics state, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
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
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page (default size)
            document.OpenPage(0, 0);

            // Create rectangle and path
            var rect = new RectangleF(100, 100, 200, 150);
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(rect);

            // Save graphics state, apply shear, set paint, fill, then restore state
            document.WriteGraphicsSave();
            document.Shear(0.1f, 0.2f);
            document.SetPaint(new SolidBrush(Color.Pink));
            document.Fill(path);
            document.WriteGraphicsRestore();

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
