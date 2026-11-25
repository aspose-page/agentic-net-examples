// Title: Load EPS
// Description: Load EPS, define bounding box isolating central graphic element, and crop to produce centered EPS file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, crop
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/what-is-eps-file/
// Source: https://docs.aspose.com/page/net/convert/
// Source: https://docs.aspose.com/page/net/aspose-page-for-net-21-10-release-notes/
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
        string outputPath = "cropped.eps";

        // Create a simple EPS file if it does not exist
        if (!File.Exists(inputPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n%%BoundingBox: 0 0 200 200\nnewpath 50 50 moveto 150 50 lineto 150 150 lineto 50 150 lineto closepath stroke\nshowpage\n%%EOF";
            File.WriteAllText(inputPath, epsContent);
        }

        try
        {
            // Load the EPS document
            var document = new PsDocument(inputPath);

            // Extract the original bounding box [llx, lly, urx, ury]
            int[] bbox = document.ExtractEpsBoundingBox();
            if (bbox == null || bbox.Length != 4)
                throw new InvalidOperationException("Unable to extract EPS bounding box.");

            float llx = bbox[0];
            float lly = bbox[1];
            float urx = bbox[2];
            float ury = bbox[3];

            // Compute center of the original box
            float centerX = (llx + urx) / 2f;
            float centerY = (lly + ury) / 2f;

            // Define a new box that is half the size of the original, centered
            float newWidth = (urx - llx) / 2f;
            float newHeight = (ury - lly) / 2f;

            float newLlx = centerX - newWidth / 2f;
            float newLly = centerY - newHeight / 2f;
            float newUrx = centerX + newWidth / 2f;
            float newUry = centerY + newHeight / 2f;

            float[] newBox = new float[] { newLlx, newLly, newUrx, newUry };

            // Crop the EPS and save to a new file
            using (var outStream = File.Create(outputPath))
            {
                document.CropEps(outStream, newBox);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
