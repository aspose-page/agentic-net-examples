// Title: Load EPS
// Description: Load EPS, modify XMP metadata to add creation date, then crop using bounding box that retains full content.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, metadata, xmp, crop
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "output_modified_cropped.eps";

        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);

            // Modify XMP metadata: add creation date
            XmpMetadata xmp = document.GetXmpMetadata();
            DateTime now = DateTime.UtcNow;
            xmp.Add("xmp:CreateDate", new XmpValue(now));

            // Get full bounding box and crop (no actual cropping)
            int[] bbox = document.ExtractEpsBoundingBox(); // [llx, lly, urx, ury]
            float[] cropBox = bbox.Select(i => (float)i).ToArray();

            // Crop and save EPS with updated metadata
            document.CropEps(outputPath, cropBox);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
