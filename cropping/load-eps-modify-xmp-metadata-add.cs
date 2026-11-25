// Title: Load EPS
// Description: Load EPS, modify XMP metadata to add creation date, then crop using bounding box that retains full content.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, metadata, xmp, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        File.WriteAllText(inputPath,
            "%!PS-Adobe-3.0 EPSF-3.0\n" +
            "%%BoundingBox: 0 0 100 100\n" +
            "newpath 0 0 moveto 100 0 lineto 100 100 lineto 0 100 lineto closepath stroke\n" +
            "showpage");

        var document = new PsDocument(inputPath);

        var xmp = document.GetXmpMetadata();
        xmp["xmp:CreateDate"] = new XmpValue(DateTime.UtcNow);

        int[] bboxInt = document.ExtractEpsBoundingBox();
        Single[] bbox = new Single[bboxInt.Length];
        for (int i = 0; i < bboxInt.Length; i++)
            bbox[i] = bboxInt[i];

        string outputPath = "output.eps";
        document.CropEps(outputPath, bbox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
