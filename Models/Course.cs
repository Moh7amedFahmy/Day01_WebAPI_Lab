using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Models
{
    [Table("Courses")]
    public class Course
    {
        [Key]
        public int ID { get; set; }

        [StringLength(50)]
        public string? Crs_name { get; set; }

        [StringLength(150)]
        public string? crs_desc { get; set; }

        public int? Duration { get; set; }
    }
}