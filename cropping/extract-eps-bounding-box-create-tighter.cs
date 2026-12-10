// Title: Extract EPS bounding box
// Description: Extract EPS bounding box, create tighter box with 10‑point insets, and crop to produce tighter EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        string outputPath = "output.eps";

        // Create a simple EPS file if it does not exist
        if (!File.Exists(inputPath))
        {
            string epsContent = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 200
%%HiResBoundingBox: 0 0 200 200
newpath
0 0 moveto
200 0 lineto
200 200 lineto
0 200 lineto
closepath
stroke
showpage
";
            File.WriteAllText(inputPath, epsContent);
        }

        try
        {
            // Load the EPS document
            PsDocument document = new PsDocument(inputPath);

            // Extract the original bounding box
            int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]

            // Create a tighter bounding box with 10‑point insets
            float[] newBox = new float[4];
            newBox[0] = bbox[0] + 10f; // llx
            newBox[1] = bbox[1] + 10f; // lly
            newBox[2] = bbox[2] - 10f; // urx
            newBox[3] = bbox[3] - 10f; // ury

            // Crop the EPS to the new bounding box and save
            document.CropEps(outputPath, newBox);

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
