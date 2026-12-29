// Title: Apply PsSaveOptions with A4 page size
// Description: Create a PsDocument, apply PsSaveOptions with A4 page size, fill multiple shapes each with predefined HatchBrush, and save.
// Category: Hatch Patterns
// Tags: aspose-page, dotnet, csharp, hatch-patterns, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-hatch-patterns/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.Drawing;

using SystemColor = System.Drawing.Color;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new Aspose.Page.Drawing.Size(595, 842); // A4 size in points

            PsDocument document = new PsDocument(outStream, options, false);

            // Rectangle with hatch fill and stroke
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));
            document.SetPaint(new HatchBrush(HatchStyle.Horizontal, SystemColor.Blue, SystemColor.Yellow));
            document.Fill(rectPath);
            Pen rectPen = new Pen(new HatchBrush(HatchStyle.DiagonalCross, SystemColor.Red, SystemColor.White), 3);
            document.SetStroke(rectPen);
            document.Draw(rectPath);

            // Ellipse with different hatch patterns
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(350, 100, 150, 150));
            document.SetPaint(new HatchBrush(HatchStyle.Percent50, SystemColor.Green, SystemColor.LightGray));
            document.Fill(ellipsePath);
            Pen ellipsePen = new Pen(new HatchBrush(HatchStyle.ZigZag, SystemColor.Purple, SystemColor.Transparent), 2);
            document.SetStroke(ellipsePen);
            document.Draw(ellipsePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
