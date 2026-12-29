// Title: Add an ellipse shape
// Description: Create a PsDocument, add an ellipse shape, set its fill color, and save using default options.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, shape
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "ellipse.ps";
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddEllipse(new System.Drawing.RectangleF(100, 100, 200, 150));

            document.SetPaint(new System.Drawing.SolidBrush(System.Drawing.Color.Blue));
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
