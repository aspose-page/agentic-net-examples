// Title: Modify its XMP metadata to add author information
// Description: Load an EPS file, modify its XMP metadata to add author information, and save.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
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
        string inputPath = "data/sample.eps";
        string outputPath = "output.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            XmpMetadata xmp = document.GetXmpMetadata();

            // Add author information (dc:creator)
            if (!xmp.Contains("dc:creator"))
            {
                xmp.Add("dc:creator", new XmpValue("John Doe"));
            }
            else
            {
                // If the key already exists, add another entry to the array
                xmp.AddArrayItem("dc:creator", new XmpValue("John Doe"));
            }

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
