// Title: Extract file history information from XMP metadata
// Description: Extract file history information from XMP metadata and export the details to a structured XML document.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/working-with-xm--metadata-in-eps/
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Xml;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;
using System.Drawing;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "file_history.xml";

        using (FileStream inputStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument psDoc = new PsDocument(inputStream);
            XmpMetadata xmp = psDoc.GetXmpMetadata();

            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("FileHistory");
            xmlDoc.AppendChild(root);

            void AddElement(string name, string value)
            {
                XmlElement elem = xmlDoc.CreateElement(name);
                elem.InnerText = value;
                root.AppendChild(elem);
            }

            if (xmp.Contains("xmp:CreateDate"))
                AddElement("CreateDate", xmp["xmp:CreateDate"].ToStringValue());

            if (xmp.Contains("xmp:ModifyDate"))
                AddElement("ModifyDate", xmp["xmp:ModifyDate"].ToStringValue());

            if (xmp.Contains("xmp:MetadataDate"))
                AddElement("MetadataDate", xmp["xmp:MetadataDate"].ToStringValue());

            if (xmp.Contains("xmp:CreatorTool"))
                AddElement("CreatorTool", xmp["xmp:CreatorTool"].ToStringValue());

            if (xmp.Contains("xmpTPg:NPages"))
                AddElement("NPages", xmp["xmpTPg:NPages"].ToStringValue());

            if (xmp.Contains("xmpTPg:MaxPageSize"))
            {
                var maxPageSize = xmp["xmpTPg:MaxPageSize"];
                if (maxPageSize.IsNamedValues)
                {
                    var dict = maxPageSize.ToDictionary();
                    if (dict.ContainsKey("stDim:w"))
                        AddElement("PageWidth", dict["stDim:w"].ToStringValue());
                    if (dict.ContainsKey("stDim:h"))
                        AddElement("PageHeight", dict["stDim:h"].ToStringValue());
                    if (dict.ContainsKey("stDim:unit"))
                        AddElement("PageUnit", dict["stDim:unit"].ToStringValue());
                }
            }

            xmlDoc.Save(outputPath);
        }

        Console.WriteLine($"Saved {outputPath}");
    }
}
