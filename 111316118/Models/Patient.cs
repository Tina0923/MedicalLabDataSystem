using System.ComponentModel.DataAnnotations;

namespace _111316118.Models
{
    public class Patient
    {
        [Key]
        [Required(ErrorMessage = "身份證號是必填的")]
        [StringLength(15, ErrorMessage = "身份證號不能超過15個字元")]
        public string PatientId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; }
               
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Required(ErrorMessage = "Birthday is required.")]
        public DateTime Birthday { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        public string Gender { get; set; }

        [Phone(ErrorMessage = "Invalid phone number.")]
        public string PhoneNumber { get; set; }

        public string Address { get; set; }

        // 血液檢測結果集合
        public ICollection<Bloodtest> Bloodtests { get; set; }

        // 尿液檢測結果集合
        public ICollection<Urinetest> Urinetests { get; set; }
    }
}