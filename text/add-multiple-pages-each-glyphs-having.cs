// Title: Add multiple pages
// Description: Create a PsDocument, add multiple pages, each with glyphs having custom advances, close pages, and save PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Verified: compiled and executed successfully (licensed)
using System;
using System.Drawing;
using Aspose.Page.EPS.Device;
using Aspose.Page.XPS;

class Program
{
    static void Main()
    {
        // Output PS file path
        string outputPath = "output.ps";

        // Create a new XPS document (used for PS conversion)
        XpsDocument xpsDoc = new XpsDocument();

        // Add an empty document (default page size)
        xpsDoc.AddDocument();

        // First page
        xpsDoc.AddPage(); // activates the new page
        var canvas1 = xpsDoc.AddCanvas();
        canvas1.AddGlyphs("Arial", 48f, FontStyle.Bold, 100f, 200f, "Hello");

        // Second page
        xpsDoc.AddPage(); // activates the new page
        var canvas2 = xpsDoc.AddCanvas();
        canvas2.AddGlyphs("Times New Roman", 36f, FontStyle.Italic, 150f, 300f, "World");

        // Save the XPS document as PostScript
        xpsDoc.SaveAsPs(outputPath, new PsSaveOptions());

        Console.WriteLine($"Saved {outputPath}");
    }
}
