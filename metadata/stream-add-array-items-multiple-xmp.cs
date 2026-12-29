// Title: From stream
// Description: Create PsDocument from stream, add array items to multiple XMP arrays, save modified EPS.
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
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "modified.eps";

        // Open input EPS stream
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Create PsDocument from the input stream
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates one if missing)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add items to existing XMP arrays
            // dc:creator is an rdf:Seq array in the sample file
            xmp.AddArrayItem("dc:creator", new XmpValue("AdditionalCreator"));
            // dc:subject is an rdf:Bag array in the sample file
            xmp.AddArrayItem("dc:subject", new XmpValue("NewSubject"));
            // dc:title is an rdf:Alt array; add another title entry
            xmp.AddArrayItem("dc:title", new XmpValue("AnotherTitle"));

            // Save the modified EPS to a new file while the input stream remains open
            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }

        Console.WriteLine($"Saved {Path.GetFullPath("modified.eps")}");
    }
}
