// Title: After cropping
// Description: After cropping, extract the updated EPS bounding box and embed it as XMP metadata before saving the file.
// Category: Cropping
// Tags: aspose-page, dotnet, csharp, cropping, eps, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string croppedPath = "cropped.eps";
        string finalPath = "final_with_xmp.eps";

        // Define a simple crop box (llx, lly, urx, ury)
        Single[] cropBox = new Single[] { 0f, 0f, 200f, 200f };

        // Crop the original EPS and write to a temporary file
        var cropDoc = new PsDocument(inputPath);
        cropDoc.CropEps(croppedPath, cropBox);

        // Open the cropped EPS for metadata manipulation
        using (var inputStream = new FileStream(croppedPath, FileMode.Open, FileAccess.Read))
        {
            var doc = new PsDocument(inputStream);

            // Extract the updated bounding box after cropping
            int[] bbox = doc.ExtractEpsBoundingBox();
            string bboxString = string.Join(" ", bbox);

            // Get XMP metadata (creates a new block if none exists)
            XmpMetadata xmp = doc.GetXmpMetadata();

            // Register a custom namespace for our bounding box metadata
            const string prefix = "ex";
            const string nsUri = "http://example.com/ns/1.0/";
            xmp.RegisterNamespaceUri(prefix, nsUri);

            // Add or replace the bounding box entry
            string key = $"{prefix}:BoundingBox";
            if (xmp.Contains(key))
                xmp[key] = new XmpValue(bboxString);
            else
                xmp.Add(key, new XmpValue(bboxString));

            // Save the EPS with the updated XMP metadata to the final file
            using (var outputStream = new FileStream(finalPath, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {finalPath}");
    }
}
