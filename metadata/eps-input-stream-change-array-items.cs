// Title: From EPS input stream
// Description: Create PsDocument from EPS input stream, change array items, then add simple XMP properties, and save EPS.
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

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change existing array items or add if missing
            if (xmp.Contains("dc:title"))
                xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            else
                xmp.AddArrayItem("dc:title", new XmpValue("NewTitle"));

            if (xmp.Contains("dc:creator"))
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));
            else
                xmp.AddArrayItem("dc:creator", new XmpValue("NewCreator"));

            // Add simple XMP properties
            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(12.34));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
