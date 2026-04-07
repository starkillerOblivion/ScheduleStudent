using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ScheduleStudent.Core
{
    public class Documents
    {
        [Key]
        public int DocId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsDeleted { get; set; }

        // Внешние ключи
        public int IdSubject { get; set; }
        public int IdClass { get; set; }

        // Связь с предметом
        public Subjects Subject { get; set; } // Ссылка на объект предмета
        public string SubjectTitle => Subject != null ? Subject.SubTitle : "Не указан";

        // Связь с классом
        public Classes Classes { get; set; } // Ссылка на объект класса
        public string ClassNumber => Classes != null ? Classes.Number : "Не указан";
    }
}
