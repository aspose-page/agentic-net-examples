// Title: Load EPS
// Description: Load EPS, modify its XMP metadata to include a custom title, then crop using a predefined bounding box.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, metadata, xmp, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Prepare a simple EPS file
        string inputPath = "input.eps";
        string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                            "%%BoundingBox: 0 0 300 300\n" +
                            "newpath 0 0 moveto 300 0 lineto 300 300 lineto 0 300 lineto closepath stroke\n" +
                            "showpage\n";
        File.WriteAllText(inputPath, epsContent);

        // Load EPS document
        var document = new PsDocument(inputPath);

        // Modify XMP metadata: add custom title
        XmpMetadata xmp = document.GetXmpMetadata();
        xmp.Add("dc:title", new XmpValue("Custom Title"));

        // Crop EPS using predefined bounding box [left, bottom, right, top] and save
        float[] bbox = new float[] { 50f, 50f, 250f, 250f };
        string outputPath = "modified.eps";
        document.CropEps(outputPath, bbox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
