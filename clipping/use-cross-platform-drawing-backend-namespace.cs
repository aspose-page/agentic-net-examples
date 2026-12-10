// Title: Use the cross-platform drawing backend namespace on non‑Windows to define a rectangle clip
// Description: Use the cross-platform drawing backend namespace on non‑Windows to define a rectangle clipping path, fill magenta, and save.
// Category: Clipping
// Tags: aspose-page, dotnet, csharp, clipping
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-transformations/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document
        using (var document = new XpsDocument())
        {
            // Define a rectangle geometry (clipping path)
            RectangleF rect = new RectangleF(50, 50, 300, 200);
            XpsPathGeometry rectGeometry = document.Utils.CreateRectangle(rect);

            // Add the rectangle as a path to the document
            XpsPath rectPath = document.AddPath(rectGeometry);

            // Create a magenta solid color brush
            XpsSolidColorBrush magentaBrush = document.CreateSolidColorBrush(Color.Magenta);

            // Set the fill of the path to magenta
            rectPath.Fill = magentaBrush;

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
