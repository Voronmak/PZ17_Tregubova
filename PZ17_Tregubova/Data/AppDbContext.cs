using Microsoft.EntityFrameworkCore;
using PZ17_Tregubova.Models;
using Task = PZ17_Tregubova.Models.Task;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options): base(options)
        {
        }

        public DbSet<Member> Members { get; set; }

        public DbSet<Task> Tasks { get; set; }

        public DbSet<Room> Rooms { get; set; }

        public DbSet<Execution> Executions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Task>()
                .HasOne(t => t.Room)
                .WithMany(r => r.Tasks)
                .HasForeignKey(t => t.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Execution>()
                .HasOne(e => e.Task)
                .WithMany(t => t.Executions)
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Execution>()
                .HasOne(e => e.Member)
                .WithMany(m => m.Executions)
                .HasForeignKey(e => e.MemberId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Member>()
                .Property(m => m.FullName)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Member>()
                .Property(m => m.Role)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Room>()
                .Property(r => r.Name)
                .IsRequired()
                .HasMaxLength(100);

            modelBuilder.Entity<Room>()
                .Property(r => r.Description)
                .HasMaxLength(300);

            modelBuilder.Entity<Task>()
                .Property(t => t.Title)
                .IsRequired()
                .HasMaxLength(150);

            modelBuilder.Entity<Task>()
                .Property(t => t.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<Execution>()
                .Property(e => e.Comment)
                .HasMaxLength(500);

            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Member>().HasData(
                new Member
                {
                    Id = 1,
                    FullName = "Иван Иванов",
                    Role = "Отец"
                },
                new Member
                {
                    Id = 2,
                    FullName = "Анна Иванова",
                    Role = "Мать"
                },
                new Member
                {
                    Id = 3,
                    FullName = "Петр Иванов",
                    Role = "Сын"
                },
                new Member
                {
                    Id = 4,
                    FullName = "Мария Иванова",
                    Role = "Дочь"
                },
                new Member
                {
                    Id = 5,
                    FullName = "Елена Иванова",
                    Role = "Бабушка"
                }
            );

            modelBuilder.Entity<Room>().HasData(
                new Room
                {
                    Id = 1,
                    Name = "Кухня",
                    Description = "Кухонное помещение"
                },
                new Room
                {
                    Id = 2,
                    Name = "Гостиная",
                    Description = "Общая комната для отдыха"
                },
                new Room
                {
                    Id = 3,
                    Name = "Спальня",
                    Description = "Спальная комната"
                },
                new Room
                {
                    Id = 4,
                    Name = "Ванная",
                    Description = "Ванная комната"
                },
                new Room
                {
                    Id = 5,
                    Name = "Прихожая",
                    Description = "Входная зона дома"
                }
            );

            modelBuilder.Entity<Task>().HasData(
                new Task
                {
                    Id = 1,
                    Title = "Помыть посуду",
                    Description = "Вымыть всю посуду после ужина",
                    IsCompleted = false,
                    DueDate = new DateTime(2026, 12, 20),
                    RoomId = 1
                },
                new Task
                {
                    Id = 2,
                    Title = "Пропылесосить пол",
                    Description = "Убрать пыль и мусор с пола",
                    IsCompleted = false,
                    DueDate = new DateTime(2026, 12, 21),
                    RoomId = 2
                },
                new Task
                {
                    Id = 3,
                    Title = "Заправить кровать",
                    Description = "Привести кровать в порядок",
                    IsCompleted = true,
                    DueDate = new DateTime(2026, 12, 19),
                    RoomId = 3
                },
                new Task
                {
                    Id = 4,
                    Title = "Помыть раковину",
                    Description = "Очистить раковину и смеситель",
                    IsCompleted = false,
                    DueDate = new DateTime(2026, 12, 22),
                    RoomId = 4
                },
                new Task
                {
                    Id = 5,
                    Title = "Убрать обувь",
                    Description = "Расставить обувь по местам",
                    IsCompleted = true,
                    DueDate = new DateTime(2026, 12, 19),
                    RoomId = 5
                }
            );

            modelBuilder.Entity<Execution>().HasData(
                new Execution
                {
                    Id = 1,
                    TaskId = 3,
                    MemberId = 1,
                    ExecutedAt = new DateTime(2026, 12, 19, 8, 0, 0),
                    Comment = "Кровать заправлена"
                },
                new Execution
                {
                    Id = 2,
                    TaskId = 5,
                    MemberId = 2,
                    ExecutedAt = new DateTime(2026, 12, 19, 9, 0, 0),
                    Comment = "Обувь расставлена"
                },
                new Execution
                {
                    Id = 3,
                    TaskId = 1,
                    MemberId = 3,
                    ExecutedAt = new DateTime(2026, 12, 18, 19, 0, 0),
                    Comment = "Посуду вымыл после ужина"
                },
                new Execution
                {
                    Id = 4,
                    TaskId = 2,
                    MemberId = 4,
                    ExecutedAt = new DateTime(2026, 12, 18, 17, 0, 0),
                    Comment = "Проведена уборка гостиной"
                },
                new Execution
                {
                    Id = 5,
                    TaskId = 4,
                    MemberId = 5,
                    ExecutedAt = new DateTime(2026, 12, 18, 10, 0, 0),
                    Comment = "Раковина очищена"
                }
            );
        }
    }
}
