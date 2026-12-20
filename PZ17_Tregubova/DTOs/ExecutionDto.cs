using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.DTOs
{
    public class ExecutionDto
    {
        public int Id { get; set; }

        public int TaskId { get; set; }

        public int MemberId { get; set; }

        public DateTime ExecutedAt { get; set; }

        public string Comment { get; set; } = string.Empty;
    }

    public class CreateExecutionDto
    {
        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать задачу.")]
        public int TaskId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Необходимо выбрать члена семьи.")]
        public int MemberId { get; set; }

        public DateTime ExecutedAt { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; } = string.Empty;
    }

    public class UpdateExecutionDto
    {
        [Range(1, int.MaxValue)]
        public int TaskId { get; set; }

        [Range(1, int.MaxValue)]
        public int MemberId { get; set; }

        public DateTime ExecutedAt { get; set; }

        [MaxLength(500)]
        public string Comment { get; set; } = string.Empty;
    }
}