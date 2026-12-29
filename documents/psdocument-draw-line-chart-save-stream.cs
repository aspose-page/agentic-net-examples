// Title: Using PsDocument
// Description: Create a PS document using PsDocument, draw a line chart, and save to a stream.
// Category: Documents
// Tags: aspose-page, dotnet, csharp, documents
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
// Source: https://docs.aspose.com/page/net/ps/working-with-shapes/
// Source: https://docs.aspose.com/page/net/ps/working-with-clips/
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

        using (MemoryStream ms = new MemoryStream())
        {
            PsSaveOptions options = new PsSaveOptions();
            PsDocument document = new PsDocument(ms, options);

            document.OpenPage();

            var path = new System.Drawing.Drawing2D.GraphicsPath();

            float[] xs = { 100f, 150f, 200f, 250f, 300f };
            float[] ys = { 300f, 250f, 200f, 150f, 100f };

            for (int i = 0; i < xs.Length - 1; i++)
            {
                path.AddLine(xs[i], ys[i], xs[i + 1], ys[i + 1]);
            }

            using (Pen pen = new Pen(Color.Blue, 2))
            {
                document.SetStroke(pen);
                document.Draw(path);
            }

            document.ClosePage();
            document.Save();

            File.WriteAllBytes(outputPath, ms.ToArray());
            Console.WriteLine($"Saved {outputPath}");
        }
    }
}
