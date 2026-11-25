// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, reduce height by 25 points, and crop to produce a shorter EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Source: https://docs.aspose.com/page/net/convert/eps-to-bmp/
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

        // Create a simple EPS file with a known bounding box
        string epsContent = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 200
newpath
0 0 moveto
200 0 lineto
200 200 lineto
0 200 lineto
closepath
stroke
showpage
%%EOF";
        File.WriteAllText(inputPath, epsContent);

        // Load the EPS document
        var document = new PsDocument(inputPath);

        // Extract the original bounding box
        int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]
        int llx = bbox[0];
        int lly = bbox[1];
        int urx = bbox[2];
        int ury = bbox[3];

        // Reduce height by 25 points
        int newUry = ury - 25;
        if (newUry < lly) newUry = lly; // ensure non-negative height

        // Prepare new bounding box
        float[] newBox = new float[] { llx, lly, urx, newUry };

        // Copy original EPS to output path
        File.Copy(inputPath, outputPath, true);

        // Crop the EPS to the new bounding box
        document.CropEps(outputPath, newBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
