using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assemente.iti
{
    #region instructor 

   
    [Table("Instructors")]
    public class Instructor
    {
        [Key] public int ID { get; set; }

        [Required, MaxLength(100)]
        [Column("Name", TypeName = "nvarchar(100)")]
        public string Name { get; set; } = string.Empty;

        [Column("Bouns", TypeName = "int")]
        public int? Bouns { get; set; }

        [Precision(12, 2)]
        [Column("Salary", TypeName = "decimal(12,2)")]
        public decimal? Salary { get; set; }

        [MaxLength(200)]
        [Column("Adress", TypeName = "nvarchar(200)")]
        public string? Adress { get; set; }

        [Precision(10, 2)]
        [Column("HourRate", TypeName = "decimal(10,2)")]
        public decimal? HourRate { get; set; }

        [Column("Dept_ID")]
        public int? Dept_ID { get; set; }
    }
    #endregion

}
