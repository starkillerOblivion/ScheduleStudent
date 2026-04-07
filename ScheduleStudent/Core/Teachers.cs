using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ScheduleStudent.Core
{
    public class Teachers
    {
        [Key]
        public int TeacherId { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public int IdSubjects { get; set; } // Внешний ключ
        public bool IsDeleted { get; set; }

        public override string ToString() => Surname;

        // Связь с предметом
        public Subjects Subject { get; set; } // Ссылка на объект предмета
        public string SubjectTitle => Subject != null ? Subject.SubTitle : "Не указан";
    }
}
