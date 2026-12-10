// Title: Instantiate PsDocument
// Description: Instantiate PsDocument, add a rectangle with fill paint, then apply a custom stroke and save.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-gradient/
// Verified: compiled and executed successfully (licensed)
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

        // Create save options (default A4 page size)
        PsSaveOptions options = new PsSaveOptions();

        // Create a PS document and open a page automatically
        PsDocument document = new PsDocument(outputPath, options, true);

        // Define a rectangle path
        GraphicsPath rectPath = new GraphicsPath();
        rectPath.AddRectangle(new RectangleF(100, 100, 200, 150));

        // Fill the rectangle with a solid blue brush
        document.SetPaint(new SolidBrush(Color.Blue));
        document.Fill(rectPath);

        // Stroke the rectangle with a thick red pen
        document.SetStroke(new Pen(new SolidBrush(Color.Red), 5));
        document.Draw(rectPath);

        // Close the page and save the document
        document.ClosePage();
        document.Save();

        Console.WriteLine($"Saved {outputPath}");
    }
}
