// Title: Build a one‑page PsDocument
// Description: Build a one‑page PsDocument, draw an ellipse with fill paint, then close page and export.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            var options = new PsSaveOptions();
            var document = new PsDocument(outPsStream, options, false);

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
