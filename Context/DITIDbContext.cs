using EFCoreAssignment_01.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.SqlServer;
namespace EFCoreAssignment_01.Context
{
    internal class DITIDbContext : DbContext
    {
        public DbSet<Topics> Topic { get; set; }
        public DbSet<Course_Ins> Course_Ins { get; set; }
        public DbSet<Stud_Courses> Stud_Course { get; set; }
        public DbSet<Departments> Department { get; set; }
        public DbSet<Instructors> Instructors { get; set; }
        public DbSet<Students> Student {  get; set; }
        public DbSet<Courses> Course { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server = . ; database = DITIDb ; Trusted_Connection = true; TrustServerCertificate = true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Course_Ins
            modelBuilder.Entity<Course_Ins>(bulder =>
            {
                bulder.ToTable("Course_Ins")
                .HasKey(k => new { k.Inst_ID, k.Course_ID });
                bulder.Property(p => p.Inst_ID )
                .ValueGeneratedNever();
                bulder.Property(p => p.Course_ID )
                .ValueGeneratedNever();
                bulder.Property(p => p.Evaluate)
                .HasColumnType("VarChar")
                .HasMaxLength(20);
            });
            //Departments
            modelBuilder.Entity<Departments>(bulder =>
            {
                bulder.ToTable("Department")
                .HasKey(k => k.Id);
                bulder.Property(p => p.Id)
                .ValueGeneratedNever();
                bulder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(20)
                .HasColumnType("VarChar");
                bulder.Property(p => p.HiringDate)
                .HasColumnType("DateTime")
                .HasDefaultValueSql("GetDate()");    
            });
            //Topics
            modelBuilder.Entity<Topics>(builder =>
            {
                builder.ToTable("Topic")
                .HasKey(x =>  x.Id);
                builder.Property(p => p.Id)
                .ValueGeneratedNever();
                builder.Property(p => p.Name)
                .HasColumnType("VarChar")
                .HasMaxLength(30)
                .IsRequired();
            });
        }
    }
}
