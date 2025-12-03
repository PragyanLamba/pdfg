using System.Collections.Generic;
using System.IO;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Kernel.Pdf.Canvas.Parser.Listener;

namespace PDFSearch.Services
{
    /// <summary>
    /// Service for extracting text from PDF files.
    /// Uses iText7 library for PDF processing.
    /// </summary>
    public class PdfTextExtractionService
    {
        private readonly string _pdfDirectory;

        public PdfTextExtractionService(string pdfDirectory)
        {
            _pdfDirectory = pdfDirectory;
        }

        /// <summary>
        /// Extracts text content from a PDF file page by page.
        /// </summary>
        /// <param name="fileName">The PDF filename (e.g., "normal.pdf")</param>
        /// <returns>A list of tuples containing (FileName, PageNumber, PageContent)</returns>
        public List<(string FileName, int PageNumber, string Content)> ExtractPdfText(string fileName)
        {
            var results = new List<(string, int, string)>();
            var filePath = Path.Combine(_pdfDirectory, fileName);

            if (!File.Exists(filePath))
            {
                return results;
            }

            try
            {
                using (var pdfReader = new PdfReader(filePath))
                using (var pdfDocument = new PdfDocument(pdfReader))
                {
                    int pageCount = pdfDocument.GetNumberOfPages();

                    for (int i = 1; i <= pageCount; i++)
                    {
                        var page = pdfDocument.GetPage(i);
                        var strategy = new SimpleTextExtractionStrategy();
                        var pageText = PdfTextExtractor.GetTextFromPage(page, strategy);

                        // Clean up the extracted text
                        pageText = CleanText(pageText);

                        if (!string.IsNullOrWhiteSpace(pageText))
                        {
                            results.Add((fileName, i, pageText));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log or handle exception as needed
                System.Console.WriteLine($"Error extracting text from {fileName}: {ex.Message}");
            }

            return results;
        }

        /// <summary>
        /// Cleans extracted PDF text by removing extra whitespace and special characters.
        /// </summary>
        private string CleanText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return string.Empty;

            // Replace multiple spaces, tabs, and newlines with single space
            text = System.Text.RegularExpressions.Regex.Replace(text, @"\s+", " ");
            // Remove leading and trailing whitespace
            text = text.Trim();

            return text;
        }
    }
}
