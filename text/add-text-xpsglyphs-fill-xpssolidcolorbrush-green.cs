// Title: Add text using XpsGlyphs
// Description: Create an XpsDocument, add text using XpsGlyphs, fill with XpsSolidColorBrush green, and save XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        try
        {
            // Create a new XPS document with a default page
            var document = new XpsDocument();

            // Create a solid green brush
            var greenBrush = document.CreateSolidColorBrush(Color.Green);

            // Create glyphs (text) with Arial font, size 24, at position (100,100)
            var glyphs = document.CreateGlyphs("Arial", 24f, FontStyle.Regular, 100f, 100f, "Hello, XPS!");

            // Apply the green brush to the glyphs
            glyphs.Fill = greenBrush;

            // Add a canvas to the active page and place the glyphs on it
            var canvas = document.AddCanvas();
            canvas.Add(glyphs);

            // Save the XPS document
            string outputPath = "output.xps";
            document.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
