// Title: Initialize input stream
// Description: Initialize input stream, create PsDocument, modify array items, add simple XMP properties, then save EPS.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-array-items/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-properties/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        // Ensure data directory exists
        Directory.CreateDirectory("data");

        // Paths
        string sampleImagePath = Path.Combine("data", "sample.png");
        string inputEpsPath = Path.Combine("data", "input.eps");
        string outputEpsPath = "output.eps";

        // Create an EPS file from a sample image if it does not exist
        if (!File.Exists(inputEpsPath))
        {
            PsDocument.SaveImageAsEps(sampleImagePath, inputEpsPath, new PsSaveOptions());
        }

        // Open input EPS stream
        FileStream inputStream = new FileStream(inputEpsPath, FileMode.Open, FileAccess.Read);
        try
        {
            // Create PsDocument from stream
            PsDocument document = new PsDocument(inputStream);

            // Get XMP metadata (creates new if absent)
            XmpMetadata xmp = document.GetXmpMetadata();

            // Modify array items
            xmp.AddArrayItem("dc:title", new XmpValue("NewTitle"));
            xmp.AddArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Add simple XMP properties
            DateTime now = DateTime.UtcNow;
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(now));
            xmp.Add("xmp:Double1", new XmpValue(111.11));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            // Save modified EPS
            using (FileStream outputStream = new FileStream(outputEpsPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputEpsPath}");
        }
        finally
        {
            inputStream.Close();
        }
    }
}
