// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, calculate box reducing width by 15 points, and crop to produce narrower EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "sample.eps";
        string outputPath = "cropped.eps";

        // Create a simple EPS file with a known bounding box
        string epsContent = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 100 100
newpath
0 0 moveto
100 0 lineto
100 100 lineto
0 100 lineto
closepath
stroke
showpage
%%EOF";
        File.WriteAllText(inputPath, epsContent);

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the original bounding box
        int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        // Reduce width by 15 points
        int originalWidth = bbox[2] - bbox[0];
        int newWidth = originalWidth - 15;
        if (newWidth < 0) newWidth = 0;
        float newUrx = bbox[0] + newWidth;

        // Create new bounding box array
        float[] newBox = new float[] { bbox[0], bbox[1], newUrx, bbox[3] };

        // Crop the EPS using the new bounding box and save to output file
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.CropEps(outStream, newBox);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
