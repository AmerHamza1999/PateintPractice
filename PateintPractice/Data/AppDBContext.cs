namespace PateintPractice.Data
{
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Identity.Client;
    using PateintPractice.Models;

    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {
        }
        public DbSet<User> Users { get; set; }
        public DbSet<Patient> Patients { get; set; }
        public DbSet<PressureFrame> PressureFrames { get; set; }
        public DbSet<Alerts> Alerts { get; set; }
        public DbSet<Comment> Comments { get; set; }

    }
}
