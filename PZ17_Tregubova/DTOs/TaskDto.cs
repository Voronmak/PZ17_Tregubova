using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.DTOs
{
    public class TaskDto
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime DueDate { get; set; }

        public int RoomId { get; set; }
    }

    public class CreateTaskDto
    {
        [Required(ErrorMessage = "Название задачи обязательно.")]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime DueDate { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать комнату.")]
        public int RoomId { get; set; }
    }

    public class UpdateTaskDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public DateTime DueDate { get; set; }

        [Range(1, int.MaxValue)]
        public int RoomId { get; set; }
    }
}