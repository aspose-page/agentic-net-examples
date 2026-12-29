// Title: Load EPS via input stream
// Description: Load EPS via input stream, change array items, add simple XMP properties, and save EPS using output stream.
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

        FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(inputStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            // Change array items (replace first element if exists, otherwise add)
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
            xmp.Add("xmp:String1", new XmpValue("Example"));

            using (FileStream outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                document.Save(outputStream);
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            inputStream.Close();
        }
    }
}
