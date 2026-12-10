// Title: With an output stream
// Description: Create a PsDocument with an output stream, add a rectangle shape, and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes, shape
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "AddRectangle_outPS.ps";

        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();

            // Create a 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle graphics path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(250, 100, 150, 100));

            // Set paint and fill the rectangle
            document.SetPaint(new SolidBrush(Color.Orange));
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
