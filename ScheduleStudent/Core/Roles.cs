using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class Roles
    {
        [Key]
        public int RoleId { get; set; }
        public string Title { get; set; }

        public override string ToString() => Title;
    }
}
