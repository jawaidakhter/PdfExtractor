using System;
using System.IO;
using iText.Kernel.Pdf;
using iText.Kernel.Utils;

namespace PdfExtractor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("PDF First Page Extractor");
            Console.WriteLine("------------------------");

            // Get source and target directories from user
            string sourceFolder = @"C:\DataFolder\s";
            Console.WriteLine($"Enter source folder path: {sourceFolder}");
            
            string targetFolder = @"C:\DataFolder\t";
            Console.WriteLine($"Enter target folder path: {targetFolder}");

            // Validate directories
            if (!Directory.Exists(sourceFolder))
            {
                Console.WriteLine("Error: Source folder does not exist!");
                return;
            }

            // Create target directory if it doesn't exist
            if (!Directory.Exists(targetFolder))
            {
                Directory.CreateDirectory(targetFolder);
            }

            // Get all PDF files
            string[] pdfFiles = Directory.GetFiles(sourceFolder, "*.pdf");

            if (pdfFiles.Length == 0)
            {
                Console.WriteLine("No PDF files found in the source folder!");
                return;
            }

            Console.WriteLine($"\nFound {pdfFiles.Length} PDF files. Processing...\n");

            Console.WriteLine($"How many pages do you want to extract? ");
            string msg = Console.ReadLine() ?? "";
            int toPage;
            try
            {
                toPage = int.Parse(msg);
            }
            catch (Exception)
            {
                toPage = 1;
            }
            
            int successCount = 0;
            foreach (string pdfFile in pdfFiles)
            {
                try
                {
                    string fileName = Path.GetFileName(pdfFile);
                    string targetPath = Path.Combine(targetFolder, fileName);

                    // Extract first page
                    using (PdfDocument sourcePdf = new PdfDocument(new PdfReader(pdfFile)))
                    {
                        if (sourcePdf.GetNumberOfPages() == 0)
                        {
                            Console.WriteLine($"Skipping {fileName} - PDF has no pages");
                            continue;
                        }

                        using (PdfDocument targetPdf = new PdfDocument(new PdfWriter(targetPath)))
                        {
                            // Create a new PDF with just the first page
                            PdfMerger merger = new PdfMerger(targetPdf);
                            if(sourcePdf.GetNumberOfPages()>=toPage)
                                merger.Merge(sourcePdf, 1, toPage); // Extract page 1 only
                        }
                    }

                    Console.WriteLine($"Successfully processed: {fileName}");
                    successCount++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing {Path.GetFileName(pdfFile)}: {ex.Message}");
                }
            }

            Console.WriteLine($"\nProcess completed. Successfully extracted {successCount} of {pdfFiles.Length} files.");
            Console.ReadKey();
        }
    }
}