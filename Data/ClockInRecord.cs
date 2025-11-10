using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyDashboardApp.Data
{
    [Table("ClockInRecords")]
    public class ClockInRecord
    {
        [Key]
        public Guid Id { get; set; }
        
        [Required]
        [MaxLength(50)]
        public string EmployeeNo { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string EmployeeName { get; set; } = string.Empty;
        
        [Required]
        [MaxLength(100)]
        public string Department { get; set; } = string.Empty;
        
        /// <summary>
        /// 0 = 上班, 1 = 下班
        /// </summary>
        public int ClockInType { get; set; }
        
        public DateTime ClockInDateTime { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
