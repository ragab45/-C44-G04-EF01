using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assemente.iti
{
    #region StudCourse

   
    public class StudCourse
    {
        public int ID { get; set; }            // surrogate PK (EF needs a key)
        public int? stud_ID { get; set; }
        public int? Course_ID { get; set; }
        public int? Grade { get; set; }
    }
    #endregion

}
