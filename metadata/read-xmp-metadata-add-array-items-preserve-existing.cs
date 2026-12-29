// Title: Read XMP metadata
// Description: Load EPS file, read XMP metadata, add array items, preserve existing data, and save new EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.Drawing;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add a new item to the dc:subject array (rdf:Bag)
            if (xmp.Contains("dc:subject"))
                xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));
            else
                xmp.Add("dc:subject", new XmpValue("AddedSubject"));

            // Add a new creator at the beginning of the dc:creator array (rdf:Seq)
            if (xmp.Contains("dc:creator"))
                xmp.AddArrayItem("dc:creator", 0, new XmpValue("AddedCreator"));
            else
                xmp.Add("dc:creator", new XmpValue("AddedCreator"));

            // Example of adding to a custom namespace array
            const string customPrefix = "ex";
            const string customNs = "http://example.com/ns/1.0/";
            if (!xmp.Contains($"{customPrefix}:keywords"))
            {
                xmp.RegisterNamespaceUri(customPrefix, customNs);
                xmp.Add($"{customPrefix}:keywords", new XmpValue("Initial"));
            }
            xmp.AddArrayItem($"{customPrefix}:keywords", new XmpValue("AdditionalKeyword"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
