using EFC01.Models.Airline.Convention;
using EFC01.Models.Airline.Annotations;
using EFC01.Models.ITI.Convention;
using EFC01.Models.ITI.Annotations;
using Microsoft.EntityFrameworkCore;


namespace EFC01
{
    public class EFC01Context : DbContext
    {
        // Airline - Convention
        public DbSet<Airline> AirlineConv { get; set; }
        public DbSet<Employee> EmployeesConv { get; set; }
        public DbSet<Aircraft> AircraftsConv { get; set; }
        public DbSet<Route> RoutesConv { get; set; }
        public DbSet<Crew> CrewsConv { get; set; }
        public DbSet<Transaction> TransactionsConv { get; set; }

        // Airline - DataAnnotations
        public DbSet<EFC01.Models.Airline.Annotations.Airline_an> AirlineAnno { get; set; }
        public DbSet<EFC01.Models.Airline.Annotations.Employee_an> EmployeesAnno { get; set; }
        public DbSet<EFC01.Models.Airline.Annotations.Aircraft_an> AircraftsAnno { get; set; }
        public DbSet<EFC01.Models.Airline.Annotations.Route_an> RoutesAnno { get; set; }
        public DbSet<EFC01.Models.Airline.Annotations.Crew_an> CrewsAnno { get; set; }
        public DbSet<EFC01.Models.Airline.Annotations.Transaction_an> TransactionsAnno { get; set; }

        // ITI - Convention
        public DbSet<Student> StudentsConv { get; set; }
        public DbSet<Department> DepartmentsConv { get; set; }
        public DbSet<Instructor> InstructorsConv { get; set; }
        public DbSet<Course> CoursesConv { get; set; }
        public DbSet<Topic> TopicsConv { get; set; }
        public DbSet<StudentCourse> StudentCoursesConv { get; set; }
        public DbSet<InstructorCourse> CourseInstructorsConv { get; set; }

        // ITI - DataAnnotations
        public DbSet<EFC01.Models.ITI.Annotations.Student_an> StudentsAnno { get; set; }
        public DbSet<EFC01.Models.ITI.Annotations.Department_an> DepartmentsAnno { get; set; }
        public DbSet<EFC01.Models.ITI.Annotations.Instructor_an> InstructorsAnno { get; set; }
        public DbSet<EFC01.Models.ITI.Annotations.Course_an> CoursesAnno { get; set; }
        public DbSet<EFC01.Models.ITI.Annotations.Topic_an> TopicsAnno { get; set; }
        public DbSet<EFC01.Models.ITI.Annotations.StudentCourse_an> StudentCoursesAnno { get; set; }
        public DbSet<EFC01.Models.ITI.Annotations.InstructorCourse_an> CourseInstructorsAnno { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=.;Database=EFC01DB;Trusted_Connection=True;TrustServerCertificate=True;");
        }
    }
}
