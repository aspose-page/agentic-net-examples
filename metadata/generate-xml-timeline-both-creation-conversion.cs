// Title: Generate an XML timeline containing both creation
// Description: Generate an XML timeline containing both creation and conversion dates from XMP file history.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.eps";
        string outputPath = "timeline.xml";

        try
        {
            using (FileStream psStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
            {
                PsDocument document = new PsDocument(psStream);
                XmpMetadata xmp = document.GetXmpMetadata();

                string createDate = null;
                string modifyDate = null;

                if (xmp.Contains("xmp:CreateDate"))
                    createDate = xmp["xmp:CreateDate"].ToStringValue();

                if (xmp.Contains("xmp:ModifyDate"))
                    modifyDate = xmp["xmp:ModifyDate"].ToStringValue();

                XDocument timeline = new XDocument(new XElement("Timeline"));

                if (createDate != null)
                    timeline.Root.Add(new XElement("Event",
                        new XAttribute("type", "creation"),
                        createDate));

                if (modifyDate != null)
                    timeline.Root.Add(new XElement("Event",
                        new XAttribute("type", "conversion"),
                        modifyDate));

                timeline.Save(outputPath);
                Console.WriteLine($"Saved {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
