// Title: Instantiate PsSaveOptions with default settings
// Description: Instantiate PsSaveOptions with default settings, add a rectangle shape, and generate the final PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        var options = new PsSaveOptions();

        using (var outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var document = new PsDocument(outPsStream, options, false);

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(250, 100, 150, 100));

            document.SetPaint(new SolidBrush(Color.Black));
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
