// Title: Fill a heart graphics path using a predefined HatchBrush
// Description: Create a PsDocument, fill a heart graphics path using a predefined HatchBrush, then save.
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
        string outputPath = "heart_hatch.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            document.WriteGraphicsSave();
            document.Translate(150, 150);

            GraphicsPath heartPath = new GraphicsPath();
            heartPath.StartFigure();
            heartPath.AddBezier(0, 0, -50, -50, -100, 50, 0, 100);
            heartPath.AddBezier(0, 100, 100, 50, 50, -50, 0, 0);
            heartPath.CloseFigure();

            HatchBrush hatch = new HatchBrush(HatchStyle.DiagonalCross, Color.Red, Color.Yellow);
            document.SetPaint(hatch);
            document.Fill(heartPath);

            document.WriteGraphicsRestore();
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
