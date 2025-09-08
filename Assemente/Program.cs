using Microsoft.EntityFrameworkCore;

namespace Assemente.iti
{ 
    #region DBcontext 

	
    public class ItiContext : DbContext
    {
        public ItiContext(DbContextOptions<ItiContext> options) : base(options) { }

        public DbSet<Student> Students => Set<Student>();
        public DbSet<Course> Courses => Set<Course>();
        public DbSet<Topic> Topics => Set<Topic>();
        public DbSet<Department> Departments => Set<Department>();
        public DbSet<StudCourse> StudCourses => Set<StudCourse>();
        public DbSet<CourseInst> CourseInsts => Set<CourseInst>();

        public DbSet<Instructor> Instructors => Set<Instructor>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
          
        }
    }
    #endregion
}

