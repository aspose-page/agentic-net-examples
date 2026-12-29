// Title: Draw a heart graphics path using a Pen built from a predefined HatchBrush
// Description: Create a PsDocument, draw a heart graphics path using a Pen built from a predefined HatchBrush, then save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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
        string outputPath = "heart_hatch.ps";
        using (var outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            var saveOptions = new PsSaveOptions();
            var document = new PsDocument(outStream, saveOptions, false);

            document.WriteGraphicsSave();
            document.Translate(100, 100);

            var heartPath = new GraphicsPath();
            float w = 200f;
            float h = 200f;

            heartPath.StartFigure();
            heartPath.AddBezier(new PointF(w / 2, h), new PointF(0, h * 3 / 4), new PointF(0, h / 4), new PointF(w / 2, h / 4));
            heartPath.AddBezier(new PointF(w / 2, h / 4), new PointF(w, h / 4), new PointF(w, h * 3 / 4), new PointF(w / 2, h));
            heartPath.CloseFigure();

            var hatchBrush = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.White);
            var pen = new Pen(hatchBrush, 5);

            document.SetPaint(hatchBrush);
            document.Fill(heartPath);
            document.SetStroke(pen);
            document.Draw(heartPath);

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
