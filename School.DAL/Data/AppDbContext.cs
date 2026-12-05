using Microsoft.EntityFrameworkCore;
using School.DAL.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace School.DAL.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Student> students { get; set; }
        public DbSet<Parent> parents { get; set; }
    }
}
