// Title: Load a TIFF stream
// Description: Load a TIFF stream, convert to EPS, extract XMP metadata, and save the metadata as an XML file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, tiff, convert, metadata
// Product: Aspose.Page for .NET 26.9.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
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
        string tiffPath = Path.Combine("data", "sample.tif");
        string epsPath = "output.eps";
        string xmlPath = "metadata.xml";

        // Convert TIFF to EPS
        PsSaveOptions saveOptions = new PsSaveOptions();
        PsDocument.SaveImageAsEps(tiffPath, epsPath, saveOptions);

        // Load EPS and extract XMP metadata
        using (FileStream epsStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(epsStream);
            XmpMetadata xmp = epsDoc.GetXmpMetadata();

            // Create XML document with metadata
            XmlDocument xmlDoc = new XmlDocument();
            XmlDeclaration decl = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            xmlDoc.AppendChild(decl);
            XmlElement root = xmlDoc.CreateElement("xmpmeta");
            xmlDoc.AppendChild(root);

            foreach (string key in xmp.Keys)
            {
                object valueObj = xmp[key];
                string valueStr = valueObj != null ? valueObj.ToString() : string.Empty;
                XmlElement elem = xmlDoc.CreateElement(key.Replace(':', '_'));
                elem.InnerText = valueStr;
                root.AppendChild(elem);
            }

            xmlDoc.Save(xmlPath);
            Console.WriteLine($"Saved {xmlPath}");
        }
    }
}
