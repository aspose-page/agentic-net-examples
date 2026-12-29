// Title: Add a second page with a different text direction
// Description: Create an XPS document, add a second page with a different text direction, and save the XPS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, xps, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-text/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Source: https://docs.aspose.com/page/net/feature-list/
// Verified: compiled and executed successfully (evaluation)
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
        var document = new XpsDocument();

        // Create a font to be used on both pages
        var font = document.CreateFont("Arial", FontStyle.Regular);

        // ----- First page (default) – left‑to‑right text -----
        // Create glyphs
        var glyphsPage1 = document.CreateGlyphs(font, 24f, 100f, 100f, "Hello, world!");
        glyphsPage1.Fill = document.CreateSolidColorBrush(Color.Black);

        // Add a canvas to the active page (the first page) and add glyphs to it
        var canvas1 = document.AddCanvas();
        canvas1.Add(glyphsPage1);

        // ----- Add a second page -----
        // Add a new page (right‑to‑left direction will be set on its glyphs)
        var page2 = document.AddPage(false);

        // Make the newly added page the active page
        document.SelectActivePage(document.PageCount - 1);

        // Create glyphs for Hebrew text
        var glyphsPage2 = document.CreateGlyphs(font, 24f, 100f, 100f, "שלום");
        glyphsPage2.Fill = document.CreateSolidColorBrush(Color.Black);
        glyphsPage2.BidiLevel = 1; // right‑to‑left direction

        // Add a canvas to the second page and add the glyphs
        var canvas2 = document.AddCanvas();
        canvas2.Add(glyphsPage2);

        // Save the XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
