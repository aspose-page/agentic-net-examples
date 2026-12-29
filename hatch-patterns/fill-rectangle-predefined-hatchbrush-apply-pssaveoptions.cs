// Title: Fill rectangle using predefined HatchBrush
// Description: Create a PsDocument, fill rectangle using predefined HatchBrush, then apply PsSaveOptions with A4 page size and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(595, 842); // A4 size in points

            var document = new PsDocument(outPsStream, options);
            document.OpenPage(595, 842);

            var rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100f, 100f, 200f, 100f));

            using (var hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, System.Drawing.Color.Red, System.Drawing.Color.Yellow))
            {
                document.SetPaint(hatchBrush);
                document.Fill(rectPath);
            }

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
