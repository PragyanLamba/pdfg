using System;
using System.Collections.Generic;

namespace PDFSearchApp.Models
{
    public class SearchResult
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int TotalMatches { get; set; }
        public List<int> MatchingPages { get; set; }
        public string Excerpt { get; set; }
        public DateTime CreatedDate { get; set; }

        public SearchResult()
        {
            MatchingPages = new List<int>();
        }
    }

    public class PDFDocument
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int PageCount { get; set; }
        public Dictionary<int, string> Pages { get; set; }

        public PDFDocument()
        {
            Pages = new Dictionary<int, string>();
        }
    }

    public class SearchRequest
    {
        public string Query { get; set; }
    }

    public class PDFViewerModel
    {
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int PageCount { get; set; }
        public int CurrentPage { get; set; }
        public string SearchQuery { get; set; }
    }
}
