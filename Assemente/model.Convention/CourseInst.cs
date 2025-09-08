using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assemente.iti
{
    #region CourseInst

    
    public class CourseInst
    {
        public int ID { get; set; }            // surrogate PK
        public int? inst_ID { get; set; }
        public int? Course_ID { get; set; }
        public int? evaluate { get; set; }
    }
    #endregion
}
