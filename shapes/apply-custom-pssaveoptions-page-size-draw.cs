// Title: Apply custom PsSaveOptions for page size
// Description: Generate a PS document, apply custom PsSaveOptions for page size, draw a filled rectangle, and save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using APD = Aspose.Page.Drawing;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options and set custom page size (500x400 points)
            PsSaveOptions options = new PsSaveOptions();
            options.PageSize = new APD.Size(500, 400);

            // Create a 1‑page PS document (not multipaged)
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Define a rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));

            // Set fill color and fill the rectangle
            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(rectPath);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
