// Title: Use GraphicsPath to define shape
// Description: Use GraphicsPath to define shape, apply rotation transformation, fill shape, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

            // Open a page (origin at 0,0)
            document.OpenPage(0, 0);

            // Create a rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Save graphics state, apply rotation, set paint, fill, then restore state
            document.WriteGraphicsSave();
            document.Rotate(45);
            document.SetPaint(new SolidBrush(Color.Green));
            document.Fill(path);
            document.WriteGraphicsRestore();

            // Finish page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
