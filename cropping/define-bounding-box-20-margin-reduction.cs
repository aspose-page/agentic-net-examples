// Title: Define bounding box with 20% margin reduction from original
// Description: Define bounding box with 20% margin reduction from original, then crop EPS to produce reduced‑margin EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-22-4-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        string outputPath = "output.eps";

        if (!File.Exists(inputPath))
        {
            File.WriteAllText(inputPath,
                "%!PS-Adobe-3.0 EPSF-3.0\n" +
                "%%BoundingBox: 0 0 200 200\n" +
                "newpath\n" +
                "0 0 moveto\n" +
                "200 0 lineto\n" +
                "200 200 lineto\n" +
                "0 200 lineto\n" +
                "closepath\n" +
                "stroke\n" +
                "showpage\n");
        }

        try
        {
            var doc = new PsDocument(inputPath);
            int[] bbox = doc.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

            float width = bbox[2] - bbox[0];
            float height = bbox[3] - bbox[1];
            float marginX = width * 0.2f;
            float marginY = height * 0.2f;

            float newLlx = bbox[0] + marginX;
            float newLly = bbox[1] + marginY;
            float newUrx = bbox[2] - marginX;
            float newUry = bbox[3] - marginY;

            doc.CropEps(outputPath, new float[] { newLlx, newLly, newUrx, newUry });
            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
