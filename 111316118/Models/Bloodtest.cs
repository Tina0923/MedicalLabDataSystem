using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace _111316118.Models
{
    public class Bloodtest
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

        [Required(ErrorMessage = "血糖水平是必填的")]
        [Range(0, double.MaxValue, ErrorMessage = "血糖水平必須大於等於0")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal GlucoseLevel { get; set; }

        [Required(ErrorMessage = "收縮壓值是必填的")]
        public string SystolicPressure { get; set; }

        [Required(ErrorMessage = "舒張壓值是必填的")]
        public string DiastolicPressure { get; set; }

        [Required(ErrorMessage = "血色素是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Hemoglobin { get; set; }

        [Required(ErrorMessage = "白血球是必填的")]
        public int WhiteBloodCellCount { get; set; }

        [Required(ErrorMessage = "紅血球是必填的")]
        public int RedBloodCellCount { get; set; }

        [Required(ErrorMessage = "血小板是必填的")]
        public int PlateletCount { get; set; }

        [Required(ErrorMessage = "平均血球容積是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal MeanCorpuscularVolume { get; set; }

        [Required(ErrorMessage = "血球容積比是必填的")]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Hematocrit { get; set; }

        [ForeignKey("PatientId")]
        public Patient Patient { get; set; }
    }
}
