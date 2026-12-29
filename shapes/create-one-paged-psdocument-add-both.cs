// Title: Create a one‑paged PsDocument
// Description: Create a one‑paged PsDocument, add both rectangle and ellipse shapes, then close page and save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Verified: compiled and executed successfully (evaluation)
using System;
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
            // false indicates a single‑page document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Rectangle
            var rectPath = new System.Drawing.Drawing2D.GraphicsPath();
            rectPath.AddRectangle(new System.Drawing.RectangleF(100, 100, 200, 150));
            document.Fill(rectPath);

            // Ellipse
            var ellipsePath = new System.Drawing.Drawing2D.GraphicsPath();
            ellipsePath.AddEllipse(new System.Drawing.RectangleF(100, 300, 200, 150));
            document.Draw(ellipsePath);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
