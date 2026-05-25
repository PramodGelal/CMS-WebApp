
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
        public DbSet<Student> Students { get; set; }
        public DbSet<Guardian> Guardians { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Semester> Semesters { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Teacher> Teachers { get; set; }

        public DbSet<Staff> Staffs { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Result> Results { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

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
            // Subject will NOT be deleted when Semester is deleted
            // SemesterId becomes NULL
            modelBuilder.Entity<Subject>()
                .HasOne(s => s.Semester)
                .WithMany(s => s.Subjects)
                .HasForeignKey(s => s.SemesterId)
                .OnDelete(DeleteBehavior.SetNull);

            // ---------------- SUBJECT - STUDENT (Many-to-Many) ----------------
            modelBuilder.Entity<Subject>()
                .HasMany(s => s.Students)
                .WithMany(s => s.Subjects);

            // ---------------- SUBJECT - TEACHER (Many-to-Many) ----------------
            modelBuilder.Entity<Subject>()
                .HasMany(s => s.Teachers)
                .WithMany(t => t.Subjects);

            // ---------------- SUBJECT UNIQUE CODE ----------------
            modelBuilder.Entity<Subject>()
                .HasIndex(s => s.SubjectCode)
                .IsUnique();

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
                .HasOne(r => r.Subject)
                .WithMany()
                .HasForeignKey(r => r.SubjectId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------------- STUDENT CONFIG ----------------
            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            // ---------------- COURSE CONFIG ----------------
            modelBuilder.Entity<Course>()
                .Property(c => c.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Course>()
                .HasIndex(c => c.Name)
                .IsUnique();

            // ---------------- SEMESTER CONFIG ----------------
            modelBuilder.Entity<Semester>()
                .HasIndex(s => new { s.CourseId, s.Name })
                .IsUnique();

            // ---------------- SUBJECT CONFIG ----------------
            modelBuilder.Entity<Subject>()
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(100);

            // ---------------- TEACHER CONFIG ----------------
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
