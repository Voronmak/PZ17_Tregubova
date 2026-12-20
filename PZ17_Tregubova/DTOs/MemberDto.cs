using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.DTOs
{
    public class MemberDto
    {
        public int Id { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Role { get; set; } = string.Empty;
    }

    public class CreateMemberDto
    {
        [Required(ErrorMessage = "Имя обязательно для заполнения.")]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Роль обязательна для заполнения.")]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;
    }

    public class UpdateMemberDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = string.Empty;
    }
}
