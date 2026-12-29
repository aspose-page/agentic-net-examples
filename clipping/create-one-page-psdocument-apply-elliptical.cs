// Title: Create a one‑page PsDocument
// Description: Create a one‑page PsDocument, apply an elliptical clipping path from a rectangle, fill blue inside, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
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
        string outputPath = "ClippingEllipse.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            // create a single-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // open a page with desired size
            document.OpenPage(600, 800);

            // rectangle to be filled
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(0, 0, 300, 200));

            // ellipse clipping path derived from the same rectangle
            GraphicsPath ellipsePath = new GraphicsPath();
            ellipsePath.AddEllipse(new RectangleF(0, 0, 300, 200));

            // save current graphics state
            document.WriteGraphicsSave();

            // set clipping to the ellipse
            document.Clip(ellipsePath);

            // set paint to blue and fill the rectangle (clipped by ellipse)
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rectPath);

            // restore graphics state (remove clipping)
            document.WriteGraphicsRestore();

            // close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("ClippingEllipse.ps")}");
    }
}
