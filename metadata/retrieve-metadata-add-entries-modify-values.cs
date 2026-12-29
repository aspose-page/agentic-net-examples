// Title: Retrieve metadata
// Description: Retrieve metadata, add entries, modify values, and save EPS document with combined updates.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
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
        string outputPath = "updated.eps";

        // Open input EPS file stream
        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);

        try
        {
            // Retrieve XMP metadata (creates new if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify existing simple values
            xmp["xmp:ModifyDate"] = DateTime.UtcNow;
            xmp["dc:title"] = new XmpValue("Modified Title");

            // Add new simple properties
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(111.11));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            // Add array items
            xmp.AddArrayItem("dc:title", new XmpValue("Additional Title"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Add named value to a structure
            xmp.AddNamedValue("xmpTPg:MaxPageSize", "stDim:newKey", new XmpValue("NewValue"));

            // Save updated EPS while input stream remains open
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
