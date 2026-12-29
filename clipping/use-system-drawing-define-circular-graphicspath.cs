// Title: Use System
// Description: Use System.Drawing to define a circular GraphicsPath from a RectangleF, set clipping, draw a red circle, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangle that will bound the circle
            RectangleF bounds = new RectangleF(100, 100, 200, 200);
            GraphicsPath circlePath = new GraphicsPath();
            circlePath.AddEllipse(bounds);

            // Apply clipping using the circular path
            document.Clip(circlePath);

            // Set red paint
            document.SetPaint(new SolidBrush(Color.Red));

            // Fill the circle (clipping ensures only the circle area is drawn)
            document.Fill(circlePath);

            // Finish page and save
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
