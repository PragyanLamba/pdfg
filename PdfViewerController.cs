using Microsoft.AspNetCore.Mvc;

namespace PDFSearch.Controllers
{
    /// <summary>
    /// Controller for handling PDF viewer routing with page and search highlighting.
    /// Uses browser's built-in PDF viewer with custom highlighting support.
    /// </summary>
    public class PdfViewerController : Controller
    {
        /// <summary>
        /// GET: /PdfViewer/Open
        /// Opens the PDF file and passes page and search term parameters.
        /// </summary>
        /// <param name="file">The PDF filename (e.g., "normal.pdf").</param>
        /// <param name="page">The page number to navigate to.</param>
        /// <param name="term">The search term to highlight.</param>
        /// <returns>PDF viewer page with highlighting support.</returns>
        public IActionResult Open(string? file, int page = 1, string? term = "")
        {
            // Validate and sanitize inputs
            if (string.IsNullOrWhiteSpace(file))
                return BadRequest("PDF filename is required.");

            // Pass parameters to the view
            ViewBag.FileName = file;
            ViewBag.Page = page;
            ViewBag.SearchTerm = term ?? string.Empty;
            ViewBag.PdfUrl = $"/pdfs/{file}";

            return View("View");
        }
    }
}
