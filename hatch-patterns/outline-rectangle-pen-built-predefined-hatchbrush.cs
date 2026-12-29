// Title: Outline a rectangle using a Pen built from a predefined HatchBrush
// Description: Create a PsDocument, outline a rectangle using a Pen built from a predefined HatchBrush, then save.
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
        string outputPath = "outlined_rectangle.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            document.OpenPage(600, 800);

            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 150, 300, 200));

            HatchBrush hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.Blue, Color.Yellow);
            Pen pen = new Pen(hatch, 4);

            document.SetStroke(pen);
            document.Draw(rectPath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
