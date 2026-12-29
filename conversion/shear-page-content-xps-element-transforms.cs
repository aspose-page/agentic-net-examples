// Title: Shear page content using XPS element transforms
// Description: Load an XPS file, shear page content using XPS element transforms, and save the rendered PNG output.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, png, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-19-6-release-notes/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Aspose.Page.XPS;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.XPS.Presentation.Image;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xps";
        string outputDir = ".";
        string outputTemplate = "sheared_page";

        // Load the XPS document
        XpsDocument document = new XpsDocument(inputPath);

        // Apply a shear (skew) transform to every element on each page
        for (int pageNum = 1; pageNum <= document.PageCount; pageNum++)
        {
            XpsPage page = document.SelectActivePage(pageNum);
            for (int i = 0; i < page.Count; i++)
            {
                XpsContentElement element = page[i];
                var matrix = document.CreateMatrix(1, 0, 0, 1, 0, 0);
                matrix.Skew(30, 0); // shear by 30 degrees on X
                element.RenderTransform = matrix;
            }
        }

        // Set PNG save options
        var options = new PngSaveOptions
        {
            Resolution = 300,
            SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality
            // PageNumbers left null to render all pages
        };

        // Render pages to PNG files
        document.SaveAsImage(options, outputDir, outputTemplate);

        Console.WriteLine($"Saved PNG images to {outputDir}");
    }
}
