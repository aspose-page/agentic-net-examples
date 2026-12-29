// Title: Load EPS
// Description: Load EPS, add three XMP metadata entries, and save without altering existing values.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "output_with_xmp.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            if (!xmp.Contains("xmp:CustomInt"))
                xmp.Add("xmp:CustomInt", new XmpValue(123));

            if (!xmp.Contains("xmp:CustomString"))
                xmp.Add("xmp:CustomString", new XmpValue("Hello"));

            if (!xmp.Contains("xmp:CustomDate"))
                xmp.Add("xmp:CustomDate", new XmpValue(DateTime.UtcNow));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
