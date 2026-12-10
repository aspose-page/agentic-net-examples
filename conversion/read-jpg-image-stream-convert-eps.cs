// Title: Read a JPG image stream
// Description: Read a JPG image stream, convert to EPS, extract XMP metadata, and save the metadata as a separate XML file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
// Verified: compiled and executed successfully (licensed)
using System;
using System.IO;
using System.Xml;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;
using Aspose.Page.EPS.XMP;

class Program
{
    static void Main()
    {
        string inputJpg = Path.Combine("data", "sample.jpg");
        string epsPath = "output.eps";
        string xmlPath = "output_metadata.xml";

        // Convert JPG to EPS
        PsDocument.SaveImageAsEps(inputJpg, epsPath, new PsSaveOptions());

        // Load the generated EPS document
        PsDocument epsDocument = new PsDocument(epsPath);

        // Extract XMP metadata
        XmpMetadata xmp = epsDocument.GetXmpMetadata();

        // Create XML representation of metadata
        XmlDocument xmlDoc = new XmlDocument();
        XmlElement root = xmlDoc.CreateElement("Metadata");
        xmlDoc.AppendChild(root);

        foreach (string key in xmp.Keys)
        {
            object valueObj = xmp[key];
            string valueStr = valueObj != null ? valueObj.ToString() : string.Empty;

            XmlElement entry = xmlDoc.CreateElement("Entry");
            entry.SetAttribute("Key", key);
            entry.InnerText = valueStr;
            root.AppendChild(entry);
        }

        // Save metadata XML
        xmlDoc.Save(xmlPath);

        Console.WriteLine($"Saved {xmlPath}");
    }
}
