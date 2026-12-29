// Title: Add individual glyphs with specified positions
// Description: Create an XpsDocument, add individual glyphs with specified positions, then save the XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/xps/working-with-gradient/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;

class Program
{
    static void Main()
    {
        // Create a new XPS document with a default page
        var document = new XpsDocument();

        // Create glyphs: text "Hello", font size 36, regular style, positioned at (100,100), using Arial font
        var glyphs = document.CreateGlyphs("Hello", 36f, FontStyle.Regular, 100f, 100f, "Arial");

        // Set the fill brush to a solid blue color
        glyphs.Fill = document.CreateSolidColorBrush(Color.Blue);

        // Add the glyphs to the active page
        document.Add(glyphs);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);

        Console.WriteLine($"Saved {outputPath}");
    }
}
