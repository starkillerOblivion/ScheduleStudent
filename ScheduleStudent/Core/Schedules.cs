using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ScheduleStudent.Core
{
    public class Schedules
    {
        [Key]
        public int ScheduleId { get; set; }
        public int IdClass { get; set; } // Внешний ключ для класса
        public int IdSubject { get; set; } // Внешний ключ для предмета
        public int IdTeacher { get; set; }  // Внешний ключ для учителя
        public string Date { get; set; } // Дата расписания
        public bool IsDeleted { get; set; }

        // Связь с классом
        [ForeignKey("IdClass")]
        public Classes Class { get; set; }
        public string ClassNumber => Class != null ? Class.Number : "Не указан";

        // Связь с предметом
        [ForeignKey("IdSubject")]
        public Subjects Subject { get; set; }
        public string SubjectTitle => Subject != null ? Subject.SubTitle : "Не указан";

        // Связь с учителем
        [ForeignKey("IdTeacher")]
        public Teachers Teacher { get; set; }
        public string TeacherSurname => Teacher != null ? Teacher.Surname : "Не указан";
    }
}
