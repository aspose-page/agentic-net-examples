// Title: Create an output stream
// Description: Create an output stream, invoke CropEps with a centered square bounding box, and save the resulting EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/convert/eps-to-png/
// Source: https://docs.aspose.com/page/net/convert/eps-to-wmf/
// Source: https://docs.aspose.com/page/net/convert/eps-to-jpg/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;

class Program
{
    static void Main()
    {
        string inputPath = "input.eps";
        string outputPath = "cropped.eps";

        // Create a simple EPS file if it does not exist
        if (!File.Exists(inputPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%BoundingBox: 0 0 300 300\n" +
                                "newpath 0 0 moveto 300 0 lineto 300 300 lineto 0 300 lineto closepath stroke\n" +
                                "showpage\n";
            File.WriteAllText(inputPath, epsContent);
        }

        // Load the EPS document
        PsDocument document = new PsDocument(inputPath);

        // Determine a centered square bounding box
        Size size = document.ExtractEpsSize(); // width and height in points
        int minDim = Math.Min(size.Width, size.Height);
        float left = (size.Width - minDim) / 2f;
        float bottom = (size.Height - minDim) / 2f;
        float right = left + minDim;
        float top = bottom + minDim;
        float[] bbox = new float[] { left, bottom, right, top };

        // Crop and save to a new EPS file using an output stream
        using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
        {
            document.CropEps(outStream, bbox);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
