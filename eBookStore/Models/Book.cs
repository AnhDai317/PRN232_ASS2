using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eBookStore.Models
{
    public class Book
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int book_id { get; set; }

        [Required(ErrorMessage = "Tiêu đề sách không được để trống")]
        [StringLength(200)]
        public string title { get; set; }

        [StringLength(50)]
        public string type { get; set; }

        [Required]
        public int pub_id { get; set; }
        [ForeignKey("pub_id")] // Khóa ngoại
        public virtual Publisher Publisher { get; set; }

        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")] // Định dạng kiểu tiền tệ/số thập phân trong SQL
        public decimal price { get; set; }

        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal advance { get; set; }

        public int royalty { get; set; }

        public int ytd_sales { get; set; }

        [StringLength(500)]
        public string notes { get; set; }

        [DataType(DataType.Date)]
        public DateTime published_date { get; set; }

        // Mối quan hệ n-n thông qua bảng trung gian BookAuthor
        public virtual ICollection<BookAuthor> BookAuthors { get; set; }
    }
}