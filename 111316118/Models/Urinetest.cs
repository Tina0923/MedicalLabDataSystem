using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace _111316118.Models
{
    public class Urinetest
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "檢驗日期是必填的")]
        [DataType(DataType.Date)]
        public DateTime TestDate { get; set; }

        [Required(ErrorMessage = "患者名稱是必填的")]
        [StringLength(100, ErrorMessage = "患者名稱不能超過100個字元")]
        public string PatientName { get; set; }

        [Required(ErrorMessage = "身份證號是必填的")]
        [StringLength(15, ErrorMessage = "身份證號不能超過15個字元")]
        public string PatientId { get; set; }

        [Required(ErrorMessage = "肌酸酐是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Creatinine { get; set; }

        [Required(ErrorMessage = "尿酸是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal UricAcid { get; set; }

        [Required(ErrorMessage = "血尿素氮是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal BloodUreaNitrogen { get; set; }

        [Required(ErrorMessage = "SGOT是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SGOT { get; set; }

        [Required(ErrorMessage = "SGPT是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal SGPT { get; set; }

        [Required(ErrorMessage = "性病是必填的")]
        public string SexuallyTransmittedDisease { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }
    }
}
