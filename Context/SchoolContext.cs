using Microsoft.EntityFrameworkCore;
using MVCday2trailer.Models;




namespace MVCday2trailer.Context
{
 
        public class SchoolContext: DbContext
        {

            protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            {
                string connectionString = "Server=.;Database=MVC2;Trusted_Connection=True;TrustServerCertificate=true";
                optionsBuilder.UseSqlServer(connectionString);
            }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                var departments = new List<Department>()
            {
                 new Department {  DeptId = 1 , DeptName = "Math" },

                 new Department {  DeptId = 2 , DeptName = "Science" },
                 new Department {  DeptId = 3 , DeptName = "Arabic" },
                 new Department {  DeptId = 4 , DeptName = "English" },
            };

                var students = new List<Student>()
            {
              new Student { Id = 1, Name = "Ahmed", Age = 20 , Address = "Ismaillia",DeptId = 1 },
              new Student { Id = 2, Name = "Ali", Age = 16 , Address = "Ismaillia",DeptId = 2 },
               new Student { Id = 3, Name = "Maya", Age = 16 , Address = "Ismaillia",DeptId = 3 },
               new Student { Id = 4, Name = "Omar", Age = 15 , Address = "Ismaillia",DeptId = 4 },
                  new Student { Id = 5, Name = "Abdallah", Age = 13 ,Address = "Ismaillia",DeptId = 1 },
                   new Student { Id = 6, Name = "Hatem", Age = 16 , Address = "Ismaillia",DeptId = 2 },
               new Student { Id = 7, Name = "Wael", Age = 19 , Address = "Ismaillia", DeptId = 3},
               new Student { Id = 8, Name = "Laila", Age = 18 , Address = "Ismaillia" , DeptId = 4},
               new Student { Id = 9, Name = "Fathy", Age = 16 , Address = "Ismaillia", DeptId = 1},
                new Student { Id = 10, Name = "Osama", Age = 15 , Address = "Ismaillia" , DeptId = 2 },
            };

                modelBuilder
                    .Entity<Department>()
                    .HasData(departments);

                modelBuilder
                    .Entity<Student>()
                    .HasData(students);

                base.OnModelCreating(modelBuilder);
            }

            
            public virtual DbSet<Student> Students { get; set; }
            public virtual DbSet<Department> Departments { get; set; }

            
        }

    }

