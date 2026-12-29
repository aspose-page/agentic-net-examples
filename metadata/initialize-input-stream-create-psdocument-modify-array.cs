// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, modify array items, add simple XMP properties, then save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output_modified.eps";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add a new item to the dc:subject array
            xmp.AddArrayItem("dc:subject", new XmpValue("AddedSubject"));

            // Modify the first item of the dc:creator array if it exists, otherwise add it
            if (xmp.Contains("dc:creator"))
            {
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("ModifiedCreator"));
            }
            else
            {
                xmp.AddArrayItem("dc:creator", new XmpValue("ModifiedCreator"));
            }

            // Add simple XMP properties
            xmp.Add("xmp:Intg1", new XmpValue(123));
            xmp.Add("xmp:String1", new XmpValue("SampleString"));

            using (FileStream output = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(output);
            }
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
