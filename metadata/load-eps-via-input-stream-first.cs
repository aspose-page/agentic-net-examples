// Title: Load EPS via input stream
// Description: Load EPS via input stream, first change XMP metadata array items, then add simple properties, finally save EPS.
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
        string inputPath = Path.Combine("data", "sample.xmp.eps");
        string outputPath = "output.eps";

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        try
        {
            PsDocument document = new PsDocument(inputStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change existing array items
            if (xmp.Contains("dc:title"))
                xmp.SetArrayItem("dc:title", 0, new XmpValue("NewTitle"));
            if (xmp.Contains("dc:creator"))
                xmp.SetArrayItem("dc:creator", 0, new XmpValue("NewCreator"));

            // Add simple properties
            DateTime now = DateTime.UtcNow;
            xmp.Add("xmp:Intg1", new XmpValue(111));
            xmp.Add("xmp:Date1", new XmpValue(now));
            xmp.Add("xmp:Double1", new XmpValue(111.11D));
            xmp.Add("xmp:String1", new XmpValue("ABC"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }
        }
        finally
        {
            inputStream.Close();
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
