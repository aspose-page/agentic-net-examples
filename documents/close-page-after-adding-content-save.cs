// Title: Close the page after adding content
// Description: Create a PS document, close the page after adding content, and save the final PS file.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents, page
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-document/
// Source: https://docs.aspose.com/page/net/working-with-ps/
// Verified: compiled and executed successfully (evaluation)
using System;
using System.IO;
using System.Drawing;
using Aspose.Page.EPS;
using Aspose.Page.EPS.Device;

class Program
{
    static void Main()
    {
        string outputPath = "output.ps";
        using (Stream outPsStream = new FileStream(outputPath, FileMode.Create))
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(outPsStream, options, false);
            document.OpenPage();

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddRectangle(new RectangleF(100, 100, 200, 150));

            document.SetPaint(new SolidBrush(Color.Blue));
            document.Fill(path);

            document.ClosePage();
            document.Save();
        }

        Console.WriteLine($"Saved {Path.GetFullPath("output.ps")}");
    }
}
