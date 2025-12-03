namespace PDFSearch.Models
{
    /// <summary>
    /// Data contract for PDF search results returned to the JavaScript frontend.
    /// </summary>
    public class PdfSearchResult
    {
        /// <summary>
        /// The name of the PDF file (e.g., "report.pdf").
        /// </summary>
        public string FileName { get; set; } = string.Empty;

        /// <summary>
        /// The page number where the match was found.
        /// </summary>
        public int PageNumber { get; set; }

        /// <summary>
        /// A context snippet around the match (contains &lt;mark&gt; tags for client-side highlighting).
        /// </summary>
        public string TextSnippet { get; set; } = string.Empty;

        /// <summary>
        /// The exact term searched by the user.
        /// </summary>
        public string SearchTerm { get; set; } = string.Empty;
    }
}
