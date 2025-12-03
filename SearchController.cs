using Microsoft.AspNetCore.Mvc;
using PDFSearch.Models;
using PDFSearch.Services;
using System.Text.RegularExpressions;

namespace PDFSearch.Controllers
{
    /// <summary>
    /// Controller for handling PDF search operations.
    /// Provides a search interface and PDF text database search functionality.
    /// </summary>
    public class SearchController : Controller
    {
        private readonly IWebHostEnvironment _webHostEnvironment;
        private static List<(string FileName, int Page, string Content)>? _pdfCache;

        public SearchController(IWebHostEnvironment webHostEnvironment)
        {
            _webHostEnvironment = webHostEnvironment;
        }
        /// <summary>
        /// Gets PDF database - extracts from real PDFs if available, otherwise uses simulated data.
        /// </summary>
        private List<(string FileName, int Page, string Content)> GetPdfDatabase()
        {
            // Return cached results if available
            if (_pdfCache != null && _pdfCache.Count > 0)
            {
                return _pdfCache;
            }

            var database = new List<(string, int, string)>();
            var pdfDirectory = Path.Combine(_webHostEnvironment.WebRootPath, "pdfs");

            if (Directory.Exists(pdfDirectory))
            {
                var extractionService = new PdfTextExtractionService(pdfDirectory);

                // Try to extract text from actual PDF files
                var pdfFiles = Directory.GetFiles(pdfDirectory, "*.pdf");

                foreach (var pdfFile in pdfFiles)
                {
                    var fileName = Path.GetFileName(pdfFile);
                    var extractedData = extractionService.ExtractPdfText(fileName);
                    database.AddRange(extractedData);
                }
            }

            // If no PDFs found or extraction failed, use simulated data as fallback
            if (database.Count == 0)
            {
                database = GetSimulatedPdfDatabase();
            }

            // Cache the results
            _pdfCache = database;
            return database;
        }

        /// <summary>
        /// Simulated pre-indexed PDF database with FileName, Page, and Content.
        /// Used as fallback when real PDFs cannot be extracted.
        /// </summary>
        private static List<(string FileName, int Page, string Content)> GetSimulatedPdfDatabase()
        {
            return new List<(string, int, string)>
            {
                ("report.pdf", 1, "This is a comprehensive report on digital transformation initiatives across the enterprise. The report details our strategy and implementation timeline."),
                ("report.pdf", 2, "Section 1: Executive Summary. We have implemented cloud-based solutions to improve efficiency and reduce operational costs significantly."),
                ("report.pdf", 3, "Section 2: Cloud Migration. Our cloud infrastructure migration has been completed successfully with zero downtime."),
                ("report.pdf", 4, "Section 3: Financial Impact. The transformation resulted in a 30% reduction in IT infrastructure costs and improved system performance."),
                ("whitepaper.pdf", 1, "Advanced Machine Learning Techniques for Data Analysis. This whitepaper explores cutting-edge machine learning methodologies."),
                ("whitepaper.pdf", 2, "Chapter 1: Introduction to Machine Learning. Machine learning has revolutionized how we process and analyze large datasets."),
                ("whitepaper.pdf", 3, "Chapter 2: Neural Networks and Deep Learning. Deep learning models have shown remarkable results in image recognition and natural language processing."),
                ("whitepaper.pdf", 4, "Chapter 3: Applications. Machine learning applications span across healthcare, finance, retail, and manufacturing sectors."),
                ("guide.pdf", 1, "User Guide for Enterprise Software Suite. This guide provides comprehensive instructions for using our enterprise software."),
                ("guide.pdf", 2, "Chapter 1: Getting Started. To get started with the software suite, ensure your system meets the minimum requirements."),
                ("guide.pdf", 3, "Chapter 2: Installation and Setup. The installation process is straightforward and typically takes less than 10 minutes to complete."),
                ("guide.pdf", 4, "Chapter 3: Basic Features. The software provides robust features for data management and reporting capabilities."),
            };
        }

        /// <summary>
        /// GET: /Search/Index
        /// Displays the search interface.
        /// </summary>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// POST: /Search/Find
        /// Searches the PDF database for the given search term.
        /// Returns JSON array of PdfSearchResult objects with HTML markup for highlighting.
        /// </summary>
        /// <param name="searchTerm">The term to search for in the PDF database.</param>
        /// <returns>JSON array of search results.</returns>
        [HttpPost]
        public IActionResult Find([FromForm] string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return Json(new List<PdfSearchResult>());
            }

            var results = new List<PdfSearchResult>();
            var database = GetPdfDatabase();

            // Normalize search term - remove extra spaces for better matching
            var normalizedSearchTerm = Regex.Replace(searchTerm.Trim(), @"\s+", " ");

            // Search through the PDF database
            foreach (var (fileName, page, content) in database)
            {
                // Normalize content for comparison - remove extra spaces
                var normalizedContent = Regex.Replace(content, @"\s+", " ");

                // Case-insensitive search with normalized spacing
                if (normalizedContent.Contains(normalizedSearchTerm, StringComparison.OrdinalIgnoreCase))
                {
                    // Create a snippet with context around the matched word
                    var snippet = CreateSnippetWithHighlight(content, searchTerm);

                    results.Add(new PdfSearchResult
                    {
                        FileName = fileName,
                        PageNumber = page,
                        TextSnippet = snippet,
                        SearchTerm = searchTerm
                    });
                }
            }

            return Json(results);
        }

        /// <summary>
        /// Helper method to create a text snippet with the matched word highlighted using &lt;mark&gt; tags.
        /// Handles multi-word phrases and extra whitespace.
        /// </summary>
        /// <param name="content">The full content text.</param>
        /// <param name="searchTerm">The term to highlight.</param>
        /// <returns>A snippet with HTML &lt;mark&gt; tags around matches.</returns>
        private string CreateSnippetWithHighlight(string content, string searchTerm)
        {
            // Normalize both content and search term for comparison
            var normalizedContent = Regex.Replace(content, @"\s+", " ");
            var normalizedSearchTerm = Regex.Replace(searchTerm.Trim(), @"\s+", " ");

            // Find the first occurrence of the search term (case-insensitive)
            var index = normalizedContent.IndexOf(normalizedSearchTerm, StringComparison.OrdinalIgnoreCase);

            if (index < 0)
                return content.Substring(0, Math.Min(150, content.Length)) + "...";

            // Extract snippet with context (60 characters before and after)
            var startIndex = Math.Max(0, index - 60);
            var endIndex = Math.Min(normalizedContent.Length, index + normalizedSearchTerm.Length + 60);
            var snippet = normalizedContent.Substring(startIndex, endIndex - startIndex);

            // Add ellipsis if not starting from beginning or ending at end
            if (startIndex > 0) snippet = "..." + snippet;
            if (endIndex < normalizedContent.Length) snippet += "...";

            // Replace the search term with highlighted version (case-insensitive replacement with regex)
            // Use word boundary awareness for multi-word searches
            var escapedSearchTerm = Regex.Escape(normalizedSearchTerm);
            snippet = Regex.Replace(snippet, escapedSearchTerm, m => $"<mark>{m.Value}</mark>", RegexOptions.IgnoreCase);

            return snippet;
        }
    }
}
