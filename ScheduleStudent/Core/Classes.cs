using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class Classes
    {
        [Key]
        public int ClassId { get; set; }
        public string ClassTitle { get; set; }
        public string Number { get; set; }
        public bool IsDeleted { get; set; }

        public override string ToString() => Number;
    }
}
