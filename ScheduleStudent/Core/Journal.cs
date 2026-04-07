using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class Journal
    {
        public int JournalId { get; set; }
        public int IdStudent { get; set; }
        public int IdSubject { get; set; }
        public string Date { get; set; }
        public int Grade { get; set; }
        public bool IsDeleted { get; set; }
        public string StudentSurname { get; set; } // Отображаемое имя студента
        public string SubjectName { get; set; } // Отображаемое имя предмета
    }
}
