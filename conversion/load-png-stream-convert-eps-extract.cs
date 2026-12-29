// Title: Load a PNG stream
// Description: Load a PNG stream, convert to EPS, extract XMP metadata, and save the metadata as an XML file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, png, convert, metadata
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add-namespace/
// Verified: compiled and executed successfully (evaluation)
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
        string pngPath = "data/sample.png";
        string epsPath = "output.eps";
        string xmlPath = "metadata.xml";

        // Convert PNG to EPS using streams
        using (FileStream pngStream = new FileStream(pngPath, FileMode.Open, FileAccess.Read))
        using (MemoryStream epsMemory = new MemoryStream())
        {
            PsDocument.SaveImageAsEps(pngStream, epsMemory, new PsSaveOptions());
            epsMemory.Position = 0;

            // Write EPS to file
            using (FileStream epsFile = new FileStream(epsPath, FileMode.Create, FileAccess.Write))
            {
                epsMemory.CopyTo(epsFile);
            }
        }

        // Load the generated EPS and extract XMP metadata
        XmpMetadata xmp;
        using (FileStream epsStream = new FileStream(epsPath, FileMode.Open, FileAccess.Read))
        {
            PsDocument epsDoc = new PsDocument(epsStream);
            xmp = epsDoc.GetXmpMetadata();
        }

        // Save metadata as XML
        XmlDocument xmlDoc = new XmlDocument();
        XmlElement root = xmlDoc.CreateElement("XmpMetadata");
        xmlDoc.AppendChild(root);

        foreach (string key in xmp.Keys)
        {
            var value = xmp[key];
            string text = value.ToStringValue();
            XmlElement elem = xmlDoc.CreateElement(key);
            elem.InnerText = text;
            root.AppendChild(elem);
        }

        xmlDoc.Save(xmlPath);

        Console.WriteLine($"Saved EPS to {epsPath} and metadata to {xmlPath}");
    }
}
