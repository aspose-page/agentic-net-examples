// Title: Load EPS
// Description: Load EPS, apply CropEps with bounding box removing 5 points from each edge, and save trimmed EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/convert/eps-to-tiff/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        // Prepare a simple EPS file if it does not exist
        string inputPath = "input.eps";
        if (!File.Exists(inputPath))
        {
            string epsContent = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 100 100
%%EndComments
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
        }

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract original bounding box
        int[] originalBox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

        // Compute new bounding box by removing 5 points from each edge
        float[] newBox = new float[4];
        newBox[0] = originalBox[0] + 5f; // llx
        newBox[1] = originalBox[1] + 5f; // lly
        newBox[2] = originalBox[2] - 5f; // urx
        newBox[3] = originalBox[3] - 5f; // ury

        // Crop and save the trimmed EPS
        string outputPath = "trimmed.eps";
        document.CropEps(outputPath, newBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
