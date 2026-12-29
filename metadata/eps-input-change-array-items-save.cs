// Title: From EPS input
// Description: Create PsDocument from EPS input, change array items, save EPS, then reopen and add simple XMP properties.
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
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string changedArrayPath = "changed_array.eps";
        string addedPropsPath = "added_props.eps";

        // Open EPS, modify existing array items, and save
        using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change first item of dc:subject array if it exists
            if (xmp.Contains("dc:subject"))
            {
                xmp.SetArrayItem("dc:subject", 0, new XmpValue("NewSubject"));
            }

            // Change first item of dc:creator array if it exists
            if (xmp.Contains("dc:creator"))
            {
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            }

            using (FileStream outStream = new FileStream(changedArrayPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }
            Console.WriteLine($"Saved {changedArrayPath}");
        }

        // Reopen the modified EPS, add simple XMP properties, and save again
        using (FileStream inStream2 = new FileStream(changedArrayPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document2 = new PsDocument(inStream2);
            XmpMetadata xmp2 = document2.GetXmpMetadata();

            // Add simple properties
            xmp2.Add("xmp:Intg1", new XmpValue(123));
            xmp2.Add("xmp:String1", new XmpValue("Example"));
            xmp2.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));

            using (FileStream outStream2 = new FileStream(addedPropsPath, FileMode.Create, FileAccess.Write))
            {
                document2.Save(outStream2);
            }
            Console.WriteLine($"Saved {addedPropsPath}");
        }
    }
}
