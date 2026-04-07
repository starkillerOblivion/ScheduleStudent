using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace ScheduleStudent.Core
{
    public class MyContext : DbContext
    {
        public DbSet<Classes> Classes { get; set; }
        public DbSet<Documents> Documents { get; set; }
        public DbSet<Journal> Journals { get; set; }
        public DbSet<Schedules> Schedules { get; set; }
        public DbSet<Students> Students { get; set; }
        public DbSet<Subjects> Subjects { get; set; }
        public DbSet<Users> Users { get; set; }
        public DbSet<Teachers> Teachers { get; set; }
        public DbSet<Roles> Roles { get; set; }



        public MyContext() : base("DefaultConnection")
        {
            DataBaseInitializer();
        }

        private void DataBaseInitializer()
        {
            Roles[] rl = null;
            Users[] ur = null;
            Classes[] cl = null;
            Subjects[] sj = null; 
            //Students[] st = null;
            //Teachers[] tr = null;

            //if (!Teachers.Any())
            //{
            //    Teachers.AddRange(tr = new Teachers[]
            //    {
            //      new Teachers {Surname = "Афанасенко", Name = "Мария", Patronymic = "Петровна",  IsDeleted = true },
            //      new Teachers {Surname = "Ковальчук", Name = "Ирина", Patronymic = "Михайловна",  IsDeleted = true },
            //      new Teachers {Surname = "Иванов", Name = "Игорь", Patronymic = "Николаевич",   IsDeleted = true},
            //      new Teachers {Surname = "Герасимова", Name = "Татьяна", Patronymic = "Геннадьевна",  IsDeleted = true}
            //    });
            //    SaveChanges();
            //}


            //if(!Students.Any())
            //{
            //    Students.AddRange(st = new Students[]
            //    {
            //    new Students {Surname = "Петроченко", Name = "Иван", Patronymic = "Иванович", Birthday = "01.01.2010",  IsDeleted = true },
            //    new Students {Surname = "Сидоров", Name = "Сергей", Patronymic = "Николаевич", Birthday = "01.10.2011", IsDeleted = true },
            //    new Students {Surname = "Жук", Name = "Федор", Patronymic = "Сергеевич", Birthday = "30.06.2018", IsDeleted = true },
            //    new Students {Surname = "Капуста", Name = "Мария", Patronymic = "Олеговна", Birthday = "01.01.2017",  IsDeleted = true },
            //    new Students {Surname = "Водичкина", Name = "Елена", Patronymic = "Николаевна", Birthday = "01.01.2016", IsDeleted = true }
            //    });
            //    SaveChanges();
            //}




            if (!Classes.Any())
            {
                Classes.AddRange(cl = new Classes[]
                {
                    new Classes{ClassTitle = "Младшие классы", Number="1А", IsDeleted = true},
                    new Classes{ClassTitle = "Младшие классы", Number="2А", IsDeleted = true},
                    new Classes{ClassTitle = "Младшие классы", Number="3А", IsDeleted = true},
                    new Classes{ClassTitle = "Средние классы", Number="5А", IsDeleted = true},
                    new Classes{ClassTitle = "Средние классы", Number="6А", IsDeleted = true},
                    new Classes{ClassTitle = "Средние классы", Number="7А", IsDeleted = true},
                    new Classes{ClassTitle = "Средние классы", Number="8А", IsDeleted = true},
                    new Classes{ClassTitle = "Старшие классы", Number="10А", IsDeleted = true},
                    new Classes{ClassTitle = "Старшие классы", Number="10Б", IsDeleted = true},
                    new Classes{ClassTitle = "Старшие классы", Number="10Б", IsDeleted = true},
            });
                SaveChanges();
            }

            if (!Subjects.Any())
            {
                Subjects.AddRange(sj = new Subjects[]
                {
                    new Subjects{ SubTitle="Математика", Description="Обучение примерам", IsDeleted = true},
                    new Subjects{ SubTitle="Физика", Description="Естествознанием", IsDeleted = true},
                    new Subjects{ SubTitle="История", Description="Прошлое", IsDeleted = true},
                    new Subjects{ SubTitle="Русский язык", Description="Грамматика", IsDeleted = true},
                    new Subjects{ SubTitle="Русский литература", Description="Произвдения", IsDeleted = true},

                });
            SaveChanges();
        }

            if (!Roles.Any())
            {
                Roles.AddRange(rl = new Roles[]
                    {
                        new Roles { RoleId = 1, Title = "Admin" },
                        new Roles { RoleId = 2, Title = "Manager" },
                         new Roles { RoleId = 3, Title = "Student" }
                    });
                SaveChanges();
            }

            if (!Users.Any())
            {
                Users.AddRange(ur = new Users[]
                {
                    new Users { UserId = 1,
                        Login = "Administrator",
                        Password = "1234",
                        Surname = "Иванов",
                        IdRole = 1,
                        Patronymic = "Иванович",
                        IsDeleted = true,
                        Name="Иван"  },
                      new Users { UserId = 2,
                        Login = "Manager",
                        Password = "1234",
                        Surname = "Петров",
                        IdRole = 2,
                        Patronymic = "Петрович",
                        IsDeleted = true,
                        Name="Петр"  },
                       new Users { UserId = 3,
                        Login = "Student",
                        Password = "1234",
                        Surname = "Сидоров",
                        IdRole = 3,
                        Patronymic = "Сидорович",
                        IsDeleted = true,
                        Name="Сидр"  },

                });
                SaveChanges();

            }
        }
    }
}

