using System.ComponentModel.DataAnnotations;

namespace Error_Handling.Models
{
    public class Items
    {
        [Required(ErrorMessage = "Id Not be Empty")]
        public int Id { get; set; }
        [Required(ErrorMessage = "Title is Not empty")]
        [StringLength(50, ErrorMessage = "Title is not greater than 50")]
        public string Title{ get; set; }

        public string Description{ get; set; }
    }
}