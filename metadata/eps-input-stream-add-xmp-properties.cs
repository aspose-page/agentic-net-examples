// Title: From EPS input stream
// Description: Create PsDocument from EPS input stream, add XMP properties, save EPS, then create document to modify array items.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Step 1: Convert an image to EPS to obtain a file that can hold XMP metadata
        string imagePath = "data/sample.jpg";
        string intermediateEps = "temp_image.eps";
        var saveOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(imagePath, intermediateEps, saveOptions);
        Console.WriteLine($"Created intermediate EPS: {intermediateEps}");

        // Step 2: Open the EPS, add simple XMP properties, and save
        string epsWithProps = "output_with_props.eps";
        using (var inputStream = new FileStream(intermediateEps, FileMode.Open, FileAccess.Read))
        {
            var doc = new PsDocument(inputStream);
            XmpMetadata xmp = doc.GetXmpMetadata();

            // Add various property types
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(111.11));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            using (var outStream = new FileStream(epsWithProps, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outStream);
            }
        }
        Console.WriteLine($"Saved EPS with properties: {epsWithProps}");

        // Step 3: Open the EPS with properties, modify array items, and save
        string epsModifiedArray = "output_modified_array.eps";
        using (var inputStream = new FileStream(epsWithProps, FileMode.Open, FileAccess.Read))
        {
            var doc = new PsDocument(inputStream);
            XmpMetadata xmp = doc.GetXmpMetadata();

            // Add a title to the dc:title array
            xmp.AddArrayItem("dc:title", new XmpValue("NewTitleFromArray"));

            // Insert a creator at index 0 in the dc:creator array
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreatorFromArray"));

            // Optionally change an existing array item
            // xmp.SetArrayItem("dc:title", 0, new XmpValue("UpdatedTitle"));

            using (var outStream = new FileStream(epsModifiedArray, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outStream);
            }
        }
        Console.WriteLine($"Saved EPS with modified array items: {epsModifiedArray}");
    }
}
