// Title: Apply scaling transformation
// Description: Apply scaling transformation, then translation returning left and bottom, set current paint to red, fill rectangle, and save document.
// Category: Transformations
// Tags: aspose-page, dotnet, csharp, transformations
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";

        using (FileStream outStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outStream, options, false);

            // Open a page
            document.OpenPage(0, 0);

            // Save graphics state
            document.WriteGraphicsSave();

            // Apply scaling
            document.Scale(0.5f, 0.75f);

            // Apply translation to return left and bottom
            document.Translate(-250f, 200f);

            // Set paint to red
            document.SetPaint(new SolidBrush(Color.Red));

            // Create rectangle path
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(0, 0, 200, 100));

            // Fill rectangle
            document.Fill(path);

            // Restore graphics state
            document.WriteGraphicsRestore();

            // Close page and save document
            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
