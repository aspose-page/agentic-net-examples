// Title: Using an output stream
// Description: Create a PS document using an output stream, add a rectangle, apply stroke, and save with A4 size.
// Category: Shapes
// Tags: aspose-page, dotnet, csharp, shapes
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        try
        {
            using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
            {
                // Create save options with default A4 size
                PsSaveOptions options = new PsSaveOptions();

                // Create a 1-page PS document
                PsDocument document = new PsDocument(outPsStream, options, false);

                // Create a rectangle path
                GraphicsPath rectPath = new GraphicsPath();
                rectPath.AddRectangle(new RectangleF(250, 100, 150, 100));

                // Set stroke (outline) with red color and thickness 3
                document.SetStroke(new Pen(new SolidBrush(Color.Red), 3));

                // Stroke the rectangle
                document.Draw(rectPath);

                // Close the page
                document.ClosePage();

                // Save the document
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
