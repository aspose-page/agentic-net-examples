// Title: Initialize input stream for EPS
// Description: Initialize input stream for EPS, create PsDocument, change array items only, and save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps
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
        string inputPath = "data/sample.eps";
        string outputPath = "output_changed_array_items.eps";

        using (FileStream inStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(inStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            using (FileStream outStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
