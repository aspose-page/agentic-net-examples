// Title: Load EPS using input stream
// Description: Load EPS using input stream, add simple XMP properties, save file, then change array items and overwrite EPS.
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

        // Open input EPS stream
        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            // Load EPS document
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata
            XmpMetadata xmp = document.GetXmpMetadata();

            // Add simple properties
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(DateTime.UtcNow));
            xmp.Add("xmp:Double1", new XmpValue(111.11));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            // Save EPS with added properties
            using (FileStream outStream1 = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream1);
            }
            Console.WriteLine($"Saved {outputPath} with simple properties.");

            // Change array items (ensure arrays exist)
            if (!xmp.Contains("dc:subject"))
            {
                xmp.AddArrayItem("dc:subject", new XmpValue("InitialSubject"));
            }
            xmp.SetArrayItem("dc:subject", 0, new XmpValue("NewSubject"));

            if (!xmp.Contains("dc:creator"))
            {
                xmp.AddArrayItem("dc:creator", new XmpValue("InitialCreator"));
            }
            xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Overwrite EPS with updated array items
            using (FileStream outStream2 = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outStream2);
            }
            Console.WriteLine($"Overwritten {outputPath} with updated array items.");
        }
    }
}
