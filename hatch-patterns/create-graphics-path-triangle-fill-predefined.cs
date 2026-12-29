// Title: Create a graphics path for a triangle
// Description: Create a graphics path for a triangle, fill it with a predefined HatchBrush in a PsDocument, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "triangle_hatch.ps";
        using (var outStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outStream, options, false);

            document.OpenPage(0, 0);

            GraphicsPath triangle = new GraphicsPath();
            triangle.AddLine(100, 100, 300, 100);
            triangle.AddLine(300, 100, 200, 300);
            triangle.AddLine(200, 300, 100, 100);

            document.SetPaint(new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow));
            document.Fill(triangle);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
