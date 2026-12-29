// Title: Create a timeline XML file showing creation
// Description: Create a timeline XML file showing creation and conversion dates extracted from XMP file history.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Xml.Linq;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument psDocument = new PsDocument(psStream);
            XmpMetadata xmp = psDocument.GetXmpMetadata();

            string creationDate = null;
            string conversionDate = null;

            if (xmp.Contains("xmp:CreateDate"))
                creationDate = xmp["xmp:CreateDate"].ToStringValue();

            if (xmp.Contains("xmp:ModifyDate"))
                conversionDate = xmp["xmp:ModifyDate"].ToStringValue();

            XElement timeline = new XElement("Timeline",
                creationDate != null ? new XElement("Event",
                    new XAttribute("type", "Creation"),
                    new XAttribute("date", creationDate)) : null,
                conversionDate != null ? new XElement("Event",
                    new XAttribute("type", "Conversion"),
                    new XAttribute("date", conversionDate)) : null
            );

            XDocument doc = new XDocument(timeline);
            string outputPath = "timeline.xml";
            doc.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
