// Title: With XpsDocument
// Description: Load a XPS file with XpsDocument, configure the documented save options, and save TIFF output using image save options.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, xps, image, tiff
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/xps-to-tiff/
// Source: https://docs.aspose.com/page/net/convert/xps-to-png/
// Source: https://docs.aspose.com/page/net/convert/xps-to-jpg/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.XPS;
using Aspose.Page.XPS.Presentation.Image;
using Aspose.Page.XPS.XpsModel;
using Aspose.Page.Drawing.Drawing2D;

class Program
{
    static void Main()
    {
        // Create a simple XPS document and save it as input.xps
        string inputPath = "input.xps";
        var doc = new XpsDocument();

        // Create a page (required for content)
        var page = doc.AddPage();

        // Create a canvas and add it to the document
        var canvas = doc.AddCanvas();

        // Create rectangle geometry
        var rectGeometry = doc.Utils.CreateRectangle(new RectangleF(0, 0, 200, 200));

        // Create a path from the geometry
        var rectPath = doc.CreatePath(rectGeometry);

        // Set fill brush
        rectPath.Fill = doc.CreateSolidColorBrush(Color.Red);

        // Add the path to the canvas
        canvas.Add(rectPath);

        // Save the XPS document
        doc.Save(inputPath);

        // Load the XPS document from file
        using (Stream xpsStream = File.OpenRead(inputPath))
        {
            var loadedDoc = new XpsDocument(xpsStream, new XpsLoadOptions());

            // Configure TIFF save options
            var options = new TiffSaveOptions
            {
                Multipage = true
            };

            // Save as TIFF bytes
            byte[][][] result = loadedDoc.SaveAsImageBytes(options);

            // Write each page's TIFF bytes to separate files
            string outputBase = "output.tiff";
            for (int i = 0; i < result.Length; i++)
            {
                for (int j = 0; j < result[i].Length; j++)
                {
                    string outPath = $"{Path.GetFileNameWithoutExtension(outputBase)}_{i + 1}_{j + 1}{Path.GetExtension(outputBase)}";
                    File.WriteAllBytes(outPath, result[i][j]);
                    Console.WriteLine($"Saved {outPath}");
                }
            }
        }
    }
}
