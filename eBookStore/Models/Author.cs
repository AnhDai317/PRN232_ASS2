using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace eBookStore.Models
{
    public class Author
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int author_id { get; set; }

        [Required(ErrorMessage = "Họ không được để trống")]
        [StringLength(50)]
        public string last_name { get; set; }

        [Required(ErrorMessage = "Tên không được để trống")]
        [StringLength(50)]
        public string first_name { get; set; }

        [Phone(ErrorMessage = "Số điện thoại không hợp lệ")]
        [StringLength(20)]
        public string phone { get; set; }

        [StringLength(200)]
        public string address { get; set; }

        [StringLength(50)]
        public string city { get; set; }

        [StringLength(50)]
        public string state { get; set; }

        [StringLength(20)]
        public string zip { get; set; }

        [Required(ErrorMessage = "Email không được để trống")]
        [EmailAddress(ErrorMessage = "Định dạng email không hợp lệ")] // Validate Email
        [StringLength(100)]
        public string email_address { get; set; }

        // Mối quan hệ n-n thông qua bảng trung gian BookAuthor
        public virtual ICollection<BookAuthor> BookAuthors { get; set; }
    }
}