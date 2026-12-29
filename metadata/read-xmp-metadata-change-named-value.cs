// Title: Read XMP metadata
// Description: Read XMP metadata, change named value, add multiple array items, then save EPS with changes.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-named-value/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        // Open the EPS file for reading
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Load the EPS document
            PsDocument epsDoc = new PsDocument(inputStream);

            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Change a named value inside a structure
            // xmpTPg:MaxPageSize already exists in the sample file
            xmp.SetNamedValue("xmpTPg:MaxPageSize", "stDim:unit", new XmpValue("Inches"));

            // Add multiple items to an existing array (dc:subject)
            xmp.AddArrayItem("dc:subject", new XmpValue("metadata"));
            xmp.AddArrayItem("dc:subject", new XmpValue("example"));

            // Add an item at a specific index to another array (dc:creator)
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save the modified EPS to a new file while keeping the input stream open
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                epsDoc.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
