// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, change array items, write to stream, then add XMP properties and rewrite EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath1 = "changed_array_items.eps";
        string outputPath2 = "added_properties.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            // Get XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change array items
            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Save EPS with changed array items
            using (FileStream outStream1 = new FileStream(outputPath1, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream1);
            }
            Console.WriteLine($"Saved {outputPath1}");

            // Add additional XMP properties
            DateTime now = DateTime.UtcNow;
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(now));
            xmp.Add("xmp:Double1", new XmpValue(111.11));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            // Save EPS with added properties
            using (FileStream outStream2 = new FileStream(outputPath2, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream2);
            }
            Console.WriteLine($"Saved {outputPath2}");
        }
        finally
        {
            inputStream.Close();
        }
    }
}
