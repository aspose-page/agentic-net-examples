// Title: Use RectangleF to define rectangle
// Description: Use RectangleF to define rectangle, apply translation transformation, fill rectangle with orange color, save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.eps";

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a new page
            document.OpenPage(0, 0);

            // Define a rectangle
            RectangleF rect = new RectangleF(0, 0, 200, 100);
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(rect);

            // Apply translation transformation
            document.Translate(50, 100);

            // Set orange fill color
            document.SetPaint(new SolidBrush(Color.Orange));

            // Fill the rectangle
            document.Fill(path);

            // Close the page and save the document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
