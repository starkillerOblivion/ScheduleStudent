using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class Users
    {
        
        [Key]
        public int UserId { get; set; }
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public int IdRole { get; set; } // Внешний ключ
        public bool IsDeleted { get; set; }

        // Связь с ролью
        [ForeignKey("IdRole")]
        public Roles Role { get; set; }
        public string RoleTitle => Role != null ? Role.Title : "Не указана";
    }
}
