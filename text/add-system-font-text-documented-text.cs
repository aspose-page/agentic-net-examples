// Title: Add system-font text using documented text origin coordinates
// Description: Create a PS document, add system-font text using documented text origin coordinates, and save the PS file.
// Category: Text
// Tags: aspose-page, dotnet, csharp, text, font
// Product: Aspose.Page for .NET 26.10.0
// Target: net10.0
// Source: https://docs.aspose.com/page/net/ps/working-with-text/
// Source: https://docs.aspose.com/page/net/ps/working-with-textures/
// Source: https://docs.aspose.com/page/net/ps/working-with-pages/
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
        try
        {
            // Create save options (default A4 size)
            PsSaveOptions options = new PsSaveOptions();

            // Create output stream for the PS file
            using (FileStream outPsStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                // Create a new PS document
                PsDocument document = new PsDocument(outPsStream, options);

                // Open a page (origin at 0,0)
                document.OpenPage(0, 0);

                // Define text and font
                string text = "Hello, Aspose!";
                using (Font font = new Font("Times New Roman", 48, FontStyle.Bold))
                {
                    // Add text at specified coordinates (x=50, y=100)
                    document.FillText(text, font, 50, 100);
                }

                // Close the page and save the document
                document.ClosePage();
                document.Save();
            }

            Console.WriteLine($"Saved {outputPath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            throw;
        }
    }
}
