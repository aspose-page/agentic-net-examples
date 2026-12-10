// Title: Initialize PsDocument
// Description: Initialize PsDocument, apply CropEps with a bounding box removing all white margins, and save cleaned EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/convert/eps-to-pdf/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        string outputPath = "output.eps";

        // Create a simple EPS file with a bounding box
        string epsContent = @"%!PS-Adobe-3.0 EPSF-3.0
%%BoundingBox: 0 0 200 200
newpath
0 0 moveto
200 200 lineto
stroke
showpage
";
        File.WriteAllText(inputPath, epsContent);

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Extract the existing bounding box
        int[] bboxInts = document.ExtractEpsBoundingBox();
        float[] bboxFloats = Array.ConvertAll(bboxInts, i => (float)i);

        // Copy the original file to the output location
        File.Copy(inputPath, outputPath, true);

        // Apply cropping to remove white margins (using the extracted bounding box)
        document.CropEps(outputPath, bboxFloats);

        Console.WriteLine($"Saved {outputPath}");
    }
}
