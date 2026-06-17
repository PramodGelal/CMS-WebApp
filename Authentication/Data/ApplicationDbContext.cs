using Authentication.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Authentication.Data
{
    public class ApplicationDbContext :IdentityDbContext

    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options):base (options)
        {
            
        }

        //For Calendar:
        public DbSet<Events> Events { get; set; }

        public DbSet<Notice> Notices { get; set; }
        public DbSet<Student> Students { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        public DbSet<Book> Books { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<Staff> Staffs { get; set; }
     
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Result> Results { get; set; }

        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Staff>()
                .HasOne(s => s.User)
                .WithOne()
                .HasForeignKey<Staff>(s => s.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------------- STUDENT ----------------
            modelBuilder.Entity<Student>()
                .HasOne(s => s.guardian)
                .WithMany()
                .HasForeignKey(s => s.GuardianId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Student>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Students)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------------- COURSE - SEMESTER ----------------
            modelBuilder.Entity<Semester>()
                .HasOne(s => s.Course)
                .WithMany(c => c.Semesters)
                .HasForeignKey(s => s.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------------- SEMESTER - SUBJECT ----------------
            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Semester)
                .WithMany(s => s.Subjects)
                .HasForeignKey(s => s.SemesterId)
                .OnDelete(DeleteBehavior.Cascade);
           



            // ---------------- ATTENDANCE ----------------
            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(a => a.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Attendance>()
                .HasOne(a => a.Subject)
                .WithMany()
                .HasForeignKey(a => a.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------------- RESULT ----------------
            modelBuilder.Entity<Result>()
                .HasOne(r => r.Student)
                .WithMany(s => s.Results)
                .HasForeignKey(r => r.StudentId)
                .OnDelete(DeleteBehavior.Cascade);
           
            modelBuilder.Entity<Result>()
        .HasOne(r => r.Semester)
        .WithMany(s => s.Results)
        .HasForeignKey(r => r.SemesterId)
        .OnDelete(DeleteBehavior.Restrict); 

            //----------------- Staff - Role ----------------

            modelBuilder.Entity<Staff>()
                .HasOne(s => s.User)
                .WithMany()
                .HasForeignKey(s => s.UserId);

            // ------------------- Notice -----------------------
            modelBuilder.Entity<Notice>()
               .HasOne(n => n.CreatedBy)
               .WithMany()
               .HasForeignKey(n => n.CreatedByUserId)
               .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Notice>()
                .HasOne(n => n.UpdatedBy)
                .WithMany()
                .HasForeignKey(n => n.UpdatedByUserId)
                .OnDelete(DeleteBehavior.SetNull);

            // ---------------- OPTIONAL CONFIGS ----------------

            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Course>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Course>()
        .HasIndex(c => c.Name)
        .IsUnique();

            modelBuilder.Entity<Semester>()
       .HasIndex(s => new { s.CourseId, s.Name })
       .IsUnique();

            modelBuilder.Entity<Subject>()
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Teacher>()
                .Property(t => t.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Teacher>()
                .Property(t => t.Email)
                .IsRequired();
        }

    }
}
