// Title: Create an output stream
// Description: Create an output stream, instantiate PsSaveOptions with A4 size, and save a document containing an ellipse.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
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
        string outputPath = "ellipse.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options with default A4 size
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1‑paged PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create an ellipse path
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(new RectangleF(250, 100, 150, 100));

            // Set fill paint and fill the ellipse
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath(outputPath)}");
    }
}
