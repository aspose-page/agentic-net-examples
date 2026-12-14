// Title: Extract file history information from XMP metadata
// Description: Extract file history information from XMP metadata and export the details to a structured XML document.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Xml;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        const string epsPath = "sample.eps";
        const string xmlPath = "history.xml";

        // Create a simple EPS file if it does not exist
        if (!File.Exists(epsPath))
        {
            string epsContent = "%!PS-Adobe-3.0 EPSF-3.0\n" +
                                "%%Creator: SampleCreator\n" +
                                "%%CreationDate: D:20231101000000\n" +
                                "%%Title: Sample EPS\n" +
                                "%%EndComments\n";
            File.WriteAllText(epsPath, epsContent);
        }

        // Open EPS document and extract XMP metadata
        using (FileStream psStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(psStream);
            XmpMetadata xmp = document.GetXmpMetadata();

            // Prepare XML document
            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("FileHistory");
            xmlDoc.AppendChild(root);

            // List of common history properties to extract
            string[] historyKeys = new string[]
            {
                "xmp:CreatorTool",
                "xmp:CreateDate",
                "xmp:ModifyDate",
                "xmp:MetadataDate",
                "xmpMM:DocumentID",
                "xmpMM:InstanceID",
                "xmpMM:OriginalDocumentID"
            };

            foreach (string key in historyKeys)
            {
                if (xmp.Contains(key))
                {
                    var value = xmp[key];
                    string text = value != null ? value.ToStringValue() : string.Empty;
                    XmlElement elem = xmlDoc.CreateElement(key.Replace(':', '_'));
                    elem.InnerText = text;
                    root.AppendChild(elem);
                }
            }

            // Save XML
            xmlDoc.Save(xmlPath);
            Console.WriteLine($"Saved {xmlPath}");
        }
    }
}
