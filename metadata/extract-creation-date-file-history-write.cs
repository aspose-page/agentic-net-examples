// Title: Extract the creation date from file history
// Description: Extract the creation date from file history and write it to an XML element.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = Path.Combine("data", "sample.eps");
        string outputPath = "creation_date.xml";

        FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read);
        PsDocument document = new PsDocument(psStream);
        try
        {
            XmpMetadata xmp = document.GetXmpMetadata();

            string createDate = null;
            if (xmp.Contains("xmp:CreateDate"))
            {
                createDate = xmp["xmp:CreateDate"].ToStringValue();
            }

            XDocument xmlDoc = new XDocument(
                new XElement("Metadata",
                    new XElement("CreateDate", createDate ?? string.Empty)
                )
            );

            xmlDoc.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
        finally
        {
            psStream.Close();
        }
    }
}
