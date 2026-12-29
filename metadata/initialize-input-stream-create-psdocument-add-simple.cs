// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, add simple XMP properties, modify array items, and save EPS via output stream.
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
        string dataDir = "data";
        string imagePath = Path.Combine(dataDir, "sample.tif");
        string tempEpsPath = "temp.eps";

        // Convert an image to EPS to have an input EPS file
        PsDocument.SaveImageAsEps(imagePath, tempEpsPath, new PsSaveOptions());

        // Open the EPS file for reading
        using (FileStream inputStream = new FileStream(tempEpsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates new if none)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add simple properties
            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:String1", new XmpValue("TestString"));

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("Title1"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("Creator1"));

            // Modify array items
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save the modified EPS
            string outputPath = "output.eps";
            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }

        // Clean up temporary file
        if (File.Exists(tempEpsPath))
        {
            File.Delete(tempEpsPath);
        }
    }
}
