using ArithmeticTrainer.Core.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArithmeticTrainer.Core.Data
{
    public class ArithmeticTrainerContext : DbContext
    {
        public DbSet<Test> Tests { get; set; }
        public DbSet<Question> Questions { get; set; } 
        public DbSet<AnswerOption> AnswerOptions { get; set; }

        public ArithmeticTrainerContext(DbContextOptions<ArithmeticTrainerContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Test>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
                entity.HasMany(t => t.Questions).WithOne(q => q.Test).HasForeignKey(q => q.TestId).OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<AnswerOption>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.Text).IsRequired().HasMaxLength(100);
            });
        }
    }
}
