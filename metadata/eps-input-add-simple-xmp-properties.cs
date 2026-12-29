// Title: From EPS input
// Description: Create PsDocument from EPS input, add simple XMP properties, save EPS, then reopen and modify array items.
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
using Aspose.Page.EPS.XMP;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string firstOut = "output1.eps";
        string secondOut = "output2.eps";

        // Create PsDocument from EPS, add simple XMP properties, save EPS
        using (var inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            var doc = new PsDocument(inStream);
            var xmp = doc.GetXmpMetadata();

            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(12.34));
            xmp.Add("xmp:String1", new XmpValue("Sample"));

            using (var outStream = new FileStream(firstOut, FileMode.Create, FileAccess.Write))
            {
                doc.Save(outStream);
            }
        }
        Console.WriteLine($"Saved {firstOut}");

        // Reopen EPS, modify array items in XMP metadata, save again
        using (var inStream2 = new FileStream(firstOut, FileMode.Open, FileAccess.Read))
        {
            var doc2 = new PsDocument(inStream2);
            var xmp2 = doc2.GetXmpMetadata();

            if (!xmp2.Contains("dc:title"))
                xmp2.AddArrayItem("dc:title", new XmpValue("Title1"));
            if (!xmp2.Contains("dc:creator"))
                xmp2.AddArrayItem("dc:creator", new XmpValue("Creator1"));

            xmp2.SetArrayItem("dc:title", 0, new XmpValue("ModifiedTitle"));
            xmp2.SetArrayItem("dc:creator", 0, new XmpValue("ModifiedCreator"));

            using (var outStream2 = new FileStream(secondOut, FileMode.Create, FileAccess.Write))
            {
                doc2.Save(outStream2);
            }
        }
        Console.WriteLine($"Saved {secondOut}");
    }
}
