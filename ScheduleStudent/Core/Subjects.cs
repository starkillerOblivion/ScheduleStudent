using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class Subjects
    {
        [Key]
        public int SubjectId { get; set; }
        public string SubTitle { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }

        public override string ToString() => SubTitle;
    }
}
