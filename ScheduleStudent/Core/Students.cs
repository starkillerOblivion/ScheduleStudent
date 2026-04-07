using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class Students
    {
        [Key]
        public int StudentId { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public int IdClass { get; set; } // Внешний ключ
        public string Birthday { get; set; }
        public bool IsDeleted { get; set; }

        public override string ToString() => Surname;

        // Связь с классом
        public Classes Class { get; set; } // Ссылка на объект класса

        // Отображаемое название класса
        public string ClassNumber => Class != null ? Class.Number : "Не указан";
    }
}
