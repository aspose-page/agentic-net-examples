// Title: Define bounding box isolating left third of EPS image
// Description: Define bounding box isolating left third of EPS image and crop to generate left‑third EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, image, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        // Create a simple EPS file to work with
        string originalPath = "original.eps";
        using (var writer = new StreamWriter(originalPath))
        {
            writer.WriteLine("%!PS-Adobe-3.0 EPSF-3.0");
            writer.WriteLine("%%BoundingBox: 0 0 600 800");
            writer.WriteLine("newpath");
            writer.WriteLine("0 0 moveto");
            writer.WriteLine("600 0 lineto");
            writer.WriteLine("600 800 lineto");
            writer.WriteLine("0 800 lineto");
            writer.WriteLine("closepath");
            writer.WriteLine("0.5 setgray");
            writer.WriteLine("fill");
            writer.WriteLine("showpage");
        }

        // Load the EPS document
        PsDocument document = new PsDocument(originalPath);

        // Extract the original bounding box
        int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        // Compute left third bounding box
        float llx = bbox[0];
        float lly = bbox[1];
        float urx = bbox[2];
        float ury = bbox[3];
        float width = urx - llx;
        float leftThirdUrx = llx + width / 3f;

        float[] newBox = new float[] { llx, lly, leftThirdUrx, ury };

        // Crop the EPS to the left third and save
        string outputPath = "left_third.eps";
        document.CropEps(outputPath, newBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
