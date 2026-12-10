// Title: Initialize a PsDocument with the EPS file
// Description: Initialize a PsDocument with the EPS file, extract its bounding box, and crop to produce a new EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/net/working-with-ps/
// Source: https://docs.aspose.com/net/xmp-metadata/get/
// Source: https://docs.aspose.com/net/what-is-eps-file/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        string outputPath = "cropped.eps";

        if (!File.Exists(inputPath))
        {
            string epsContent = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 100
%%EndComments
newpath
0 0 moveto
200 0 lineto
200 100 lineto
0 100 lineto
closepath
stroke
showpage
%%EOF";
            File.WriteAllText(inputPath, epsContent);
        }

        PsDocument document = new PsDocument(inputPath);

        int[] bbox = document.ExtractEpsBoundingBox();
        Console.WriteLine($"Original BoundingBox: {bbox[0]} {bbox[1]} {bbox[2]} {bbox[3]}");

        float[] newBox = new float[] { 50f, 25f, 150f, 75f };
        document.CropEps(outputPath, newBox);

        Console.WriteLine($"Saved {outputPath}");
    }
}
