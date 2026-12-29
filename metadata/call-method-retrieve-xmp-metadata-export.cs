// Title: Call method to retrieve XMP metadata
// Description: Load an EPS file, call method to retrieve XMP metadata, and export it to a structured XML file.
// Category: Metadata
// Tags: aspose-page, dotnet, csharp, metadata, eps, xmp
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using System.Xml;
using System.Collections.Generic;
using Aspose.Page.EPS;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputPath = "data/sample.xmp.eps";
        string outputPath = "output.xml";

        using (FileStream input = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument document = new PsDocument(input);
            XmpMetadata xmp = document.GetXmpMetadata();

            XmlDocument xmlDoc = new XmlDocument();
            XmlElement root = xmlDoc.CreateElement("XMPMetadata");
            xmlDoc.AppendChild(root);

            foreach (string key in xmp.Keys)
            {
                XmpValue value = xmp[key];
                XmlElement element = xmlDoc.CreateElement(SanitizeElementName(key));
                AppendValue(xmlDoc, element, value);
                root.AppendChild(element);
            }

            xmlDoc.Save(outputPath);
            Console.WriteLine($"Saved {outputPath}");
        }
    }

    static string SanitizeElementName(string name)
    {
        // Replace characters not allowed in XML element names
        return name.Replace(":", "_");
    }

    static void AppendValue(XmlDocument doc, XmlElement parent, XmpValue value)
    {
        if (value == null)
        {
            parent.InnerText = "";
            return;
        }

        // Simple scalar value
        if (!value.IsArray && !value.IsNamedValues)
        {
            parent.InnerText = value.ToStringValue();
            return;
        }

        // Array of values
        if (value.IsArray)
        {
            XmpValue[] items = value.ToArray();
            foreach (XmpValue item in items)
            {
                XmlElement itemElem = doc.CreateElement("Item");
                AppendValue(doc, itemElem, item);
                parent.AppendChild(itemElem);
            }
            return;
        }

        // Named values (structure)
        if (value.IsNamedValues)
        {
            IDictionary<string, XmpValue> dict = value.ToDictionary();
            foreach (KeyValuePair<string, XmpValue> kvp in dict)
            {
                XmlElement child = doc.CreateElement(SanitizeElementName(kvp.Key));
                AppendValue(doc, child, kvp.Value);
                parent.AppendChild(child);
            }
            return;
        }

        // Fallback
        parent.InnerText = value.ToStringValue();
    }
}
