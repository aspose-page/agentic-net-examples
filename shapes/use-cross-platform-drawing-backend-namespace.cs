// Title: Use the cross-platform drawing backend namespace to draw a rectangle with custom fill colo
// Description: Use the cross-platform drawing backend namespace to draw a rectangle with custom fill color and save the PS file.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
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
        string outputPath = "output.ps";

        // Create an output stream for the PostScript document
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create a new 1-page PS document
            PsDocument document = new PsDocument(outPsStream, options, false);

            // Create a rectangle path
            GraphicsPath rectPath = new GraphicsPath();
            rectPath.AddRectangle(new RectangleF(100, 150, 200, 100));

            // Set custom fill color (e.g., teal)
            document.SetPaint(new SolidBrush(Color.Teal));

            // Fill the rectangle
            document.Fill(rectPath);

            // Close the current page
            document.ClosePage();

            // Save the document
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
