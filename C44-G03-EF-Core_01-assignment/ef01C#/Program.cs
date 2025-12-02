//using System;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;
//using Microsoft.EntityFrameworkCore;

//namespace ITI_CodeFirstApp
//{
       
//    [Table("Student")]
//    public class Student
//    {
//        [Key]
//        public int ID { get; set; }
//        public string FName { get; set; } = string.Empty;
//        public string LName { get; set; } = string.Empty;
//        public string Address { get; set; } = string.Empty;
//        public int Age { get; set; }
//        public int Dep_Id { get; set; }
//    }

//    [Table("Course")]
//    public class Course
//    {
//        [Key]
//        public int ID { get; set; }
//        public int Duration { get; set; }
//        public string Name { get; set; } = string.Empty;
//        public string Description { get; set; } = string.Empty;
//        public int Top_ID { get; set; }
//    }

//    [Table("Topic")]
//    public class Topic
//    {
//        [Key]
//        public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;
//    }

//    [Table("Department")]
//    public class Department
//    {
//        [Key]
//        public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;
//        public int Ins_ID { get; set; }
//        public DateTime HiringDate { get; set; }
//    }

//    [Table("Instructor")]
//    public class Instructor
//    {
//        [Key]
//        public int ID { get; set; }
//        public string Name { get; set; } = string.Empty;
//        public decimal Bouns { get; set; }
//        public decimal Salary { get; set; }
//        public string Adress { get; set; } = string.Empty;
//        public decimal HourRate { get; set; }
//        public int Dept_ID { get; set; }
//    }

//    [Table("Stud_Course")]
//    public class Stud_Course
//    {
//        [Key, Column(Order = 0)]
//        public int stud_ID { get; set; }
//        [Key, Column(Order = 1)]
//        public int Course_ID { get; set; }
//        public string Grade { get; set; } = string.Empty;
//    }

//    [Table("Course_Inst")]
//    public class Course_Inst
//    {
//        [Key, Column(Order = 0)]
//        public int Inst_ID { get; set; }
//        [Key, Column(Order = 1)]
//        public int Course_ID { get; set; }
//        public string Evaluate { get; set; } = string.Empty;
//    }

//    public class ITIDbContext : DbContext
//    {
//        public DbSet<Student> Students { get; set; } = null!;
//        public DbSet<Course> Courses { get; set; } = null!;
//        public DbSet<Topic> Topics { get; set; } = null!;
//        public DbSet<Department> Departments { get; set; } = null!;
//        public DbSet<Instructor> Instructors { get; set; } = null!;
//        public DbSet<Stud_Course> Stud_Courses { get; set; } = null!;
//        public DbSet<Course_Inst> Course_Insts { get; set; } = null!;

//        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//        {
//            optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=ITI_CodeFirstDB;Trusted_Connection=True;");
//        }

//        protected override void OnModelCreating(ModelBuilder modelBuilder)
//        {
//            modelBuilder.Entity<Stud_Course>().HasKey(sc => new { sc.stud_ID, sc.Course_ID });
//            modelBuilder.Entity<Course_Inst>().HasKey(ci => new { ci.Inst_ID, ci.Course_ID });

            
//            modelBuilder.Entity<Student>().HasData(
//                new Student { ID = 1, FName = "Ahmed", LName = "Ali", Address = "Cairo", Age = 22, Dep_Id = 1 },
//                new Student { ID = 2, FName = "Sara", LName = "Mohamed", Address = "Alex", Age = 21, Dep_Id = 2 }
//            );

//            modelBuilder.Entity<Course>().HasData(
//                new Course { ID = 1, Name = "C# Basics", Description = "Learn C# from scratch", Duration = 30, Top_ID = 1 },
//                new Course { ID = 2, Name = "SQL Server", Description = "Database basics", Duration = 20, Top_ID = 2 }
//            );

//            modelBuilder.Entity<Topic>().HasData(
//                new Topic { ID = 1, Name = "Programming" },
//                new Topic { ID = 2, Name = "Databases" }
//            );

//            modelBuilder.Entity<Department>().HasData(
//                new Department { ID = 1, Name = "IT", Ins_ID = 1, HiringDate = DateTime.Now },
//                new Department { ID = 2, Name = "CS", Ins_ID = 2, HiringDate = DateTime.Now }
//            );

//            modelBuilder.Entity<Instructor>().HasData(
//                new Instructor { ID = 1, Name = "Dr. Ali", Salary = 10000, Bouns = 1000, HourRate = 100, Adress = "Cairo", Dept_ID = 1 },
//                new Instructor { ID = 2, Name = "Dr. Sara", Salary = 9000, Bouns = 800, HourRate = 90, Adress = "Alex", Dept_ID = 2 }
//            );

//            modelBuilder.Entity<Stud_Course>().HasData(
//                new Stud_Course { stud_ID = 1, Course_ID = 1, Grade = "A" },
//                new Stud_Course { stud_ID = 2, Course_ID = 2, Grade = "B" }
//            );

//            modelBuilder.Entity<Course_Inst>().HasData(
//                new Course_Inst { Inst_ID = 1, Course_ID = 1, Evaluate = "Excellent" },
//                new Course_Inst { Inst_ID = 2, Course_ID = 2, Evaluate = "Good" }
//            );
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            using var context = new ITIDbContext();

//            context.Database.EnsureDeleted(); 
//            context.Database.EnsureCreated();

//            Console.WriteLine("Students:");
//            foreach (var s in context.Students)
//                Console.WriteLine($"{s.ID}: {s.FName} {s.LName}, {s.Address}, Age {s.Age}");

//            Console.WriteLine("\nCourses:");
//            foreach (var c in context.Courses)
//                Console.WriteLine($"{c.ID}: {c.Name} - {c.Description}, Duration: {c.Duration} days");

//            Console.WriteLine("\nPress any key to exit...");
//            Console.ReadKey();
//        }
//    }
//}
