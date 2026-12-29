// Title: From EPS input stream
// Description: Create PsDocument from EPS input stream, change array items, save EPS, then create document to add XMP properties.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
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
        string inputPath = "data/sample.xmp.eps";
        string changedPath = "changed_array.eps";
        string finalPath = "with_props.eps";

        // Change array items in XMP metadata
        using (var inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            var doc = new PsDocument(inStream);
            var xmp = doc.GetXmpMetadata();

            try
            {
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            }
            catch (Exception)
            {
                if (!xmp.Contains("dc:creator"))
                    xmp.AddArrayItem("dc:creator", new XmpValue("NewCreator"));
            }

            try
            {
                xmp.SetArrayItem("dc:subject", 0, new XmpValue("NewSubject"));
            }
            catch (Exception)
            {
                if (!xmp.Contains("dc:subject"))
                    xmp.AddArrayItem("dc:subject", new XmpValue("NewSubject"));
            }

            using (var outStream = new FileStream(changedPath, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outStream);
            }
        }

        Console.WriteLine($"Saved {changedPath}");

        // Add additional XMP properties
        using (var inStream2 = new FileStream(changedPath, FileMode.Open, FileAccess.Read))
        {
            var doc2 = new PsDocument(inStream2);
            var xmp2 = doc2.GetXmpMetadata();

            xmp2.Add("xmp:Intg1", new XmpValue(111));
            xmp2.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp2.Add("xmp:Double1", new XmpValue(111.11));
            xmp2.Add("xmp:String1", new XmpValue("ABC"));

            using (var outStream2 = new FileStream(finalPath, FileMode.Create, FileAccess.Write))
            {
                doc2.Save(outStream2);
            }
        }

        Console.WriteLine($"Saved {finalPath}");
    }
}
