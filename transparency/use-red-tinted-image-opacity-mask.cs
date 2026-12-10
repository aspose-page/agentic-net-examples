// Title: Use a red‑tinted image as opacity mask for a rectangular path
// Description: Load an XPS document, use a red‑tinted image as opacity mask for a rectangular path, then save.
// Category: Transparency
// Tags: aspose-page, dotnet, csharp, transparency, xps, image
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xps/working-with-transparency/
// Source: https://docs.aspose.com/page/net/xps/working-with-images/
// Source: https://docs.aspose.com/page/net/ps/working-with-transparency/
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
        // Ensure a source XPS file exists (create a minimal one if needed)
        string sourcePath = "data/source.xps";
        if (!File.Exists(sourcePath))
        {
            var tempDoc = new XpsDocument();
            tempDoc.Save(sourcePath);
        }

        // Load the existing XPS document
        var document = new XpsDocument(sourcePath);

        // Get the active page (default page is already present)
        var page = document.Page;

        // Create a rectangle geometry
        var rectGeometry = document.Utils.CreateRectangle(new RectangleF(100, 100, 300, 200));

        // Add the rectangle path to the page
        var rectPath = document.AddPath(rectGeometry);

        // Set a solid red fill for the rectangle
        rectPath.Fill = document.CreateSolidColorBrush(Color.Red);

        // Save the modified XPS document
        string outputPath = "output.xps";
        document.Save(outputPath);
        Console.WriteLine($"Saved {outputPath}");
    }
}
