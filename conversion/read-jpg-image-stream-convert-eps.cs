// Title: Read a JPG image stream
// Description: Read a JPG image stream, convert to EPS, extract XMP metadata, and save the metadata as a separate XML file.
// Category: Conversion
// Tags: aspose-page, dotnet, csharp, conversion, eps, image, jpg, convert
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/xmp-metadata/get/
// Source: https://docs.aspose.com/page/net/xmp-metadata/add/
// Source: https://docs.aspose.com/page/net/xmp-metadata/change-simple-values/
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
        // Input JPG path
        string jpgPath = "data/sample.jpg";
        // Output EPS path (optional, for inspection)
        string epsPath = "output.eps";
        // Output metadata XML path
        string xmlPath = "metadata.xml";

        // Read JPG image as stream
        using (FileStream jpgStream = File.OpenRead(jpgPath))
        {
            // Convert JPG to EPS using a memory stream
            using (MemoryStream epsMemory = new MemoryStream())
            {
                PsDocument.SaveImageAsEps(jpgStream, epsMemory, new PsSaveOptions());

                // Optionally write EPS to file for verification
                File.WriteAllBytes(epsPath, epsMemory.ToArray());

                // Reset stream position to read EPS
                epsMemory.Position = 0;

                // Load EPS document
                PsDocument epsDoc = new PsDocument(epsMemory);

                // Extract XMP metadata
                XmpMetadata xmp = epsDoc.GetXmpMetadata();

                // Build simple XML representation of metadata
                XmlDocument xmlDoc = new XmlDocument();
                XmlElement root = xmlDoc.CreateElement("XmpMetadata");
                xmlDoc.AppendChild(root);

                foreach (string key in xmp.Keys)
                {
                    XmlElement prop = xmlDoc.CreateElement("Property");
                    prop.SetAttribute("Name", key);
                    object valueObj = xmp[key];
                    prop.InnerText = valueObj != null ? valueObj.ToString() : string.Empty;
                    root.AppendChild(prop);
                }

                // Save XML file
                xmlDoc.Save(xmlPath);
                Console.WriteLine($"Saved {xmlPath}");
            }
        }
    }
}
