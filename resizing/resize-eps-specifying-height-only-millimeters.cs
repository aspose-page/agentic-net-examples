// Title: Resize EPS by specifying new height only in millimeters
// Description: Resize EPS by specifying new height only in millimeters, keep original width, and save as resized_height_mm.eps.
// Category: Resizing
// Tags: aspose-page, dotnet, csharp, resizing, eps, resize
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using Aspose.Page;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        // Input EPS file
        string inputPath = "data/sample.eps";

        // Desired new height in millimeters
        float newHeightMm = 100f; // change as needed

        // Load the EPS document
        var psDoc = new PsDocument(inputPath);

        // Get original size (in points)
        Size originalSize = psDoc.ExtractEpsSize();

        // Convert original width from points to millimeters (1 point = 1/72 inch, 1 inch = 25.4 mm)
        float widthMm = originalSize.Width * 25.4f / 72f;

        // Create new size with original width and new height in millimeters
        SizeF newSize = new SizeF(widthMm, newHeightMm);

        // Output EPS file
        string outputPath = "resized_height_mm.eps";

        // Resize EPS (specify units as millimeters)
        psDoc.ResizeEps(outputPath, newSize, Units.Millimeters);

        Console.WriteLine($"Saved {outputPath}");
    }
}
