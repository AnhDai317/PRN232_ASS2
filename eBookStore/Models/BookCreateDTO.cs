using System;
using System.Collections.Generic;

namespace eBookStore.Models
{
    public class BookCreateDTO
    {
        public int book_id { get; set; }
        public string title { get; set; }
        public string? type { get; set; }
        public int pub_id { get; set; }
        public decimal price { get; set; }
        public decimal advance { get; set; }       // thêm mới
        public int royalty { get; set; }            // thêm mới
        public int ytd_sales { get; set; }          // thêm mới
        public string? notes { get; set; }          // thêm mới
        public DateTime published_date { get; set; }
        public List<int>? author_ids { get; set; }
    }
}