using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PZ17_Tregubova.Models
{
    public class Execution
    {
        public int Id { get; set; }

        public int TaskId { get; set; }

        public int MemberId { get; set; }

        public DateTime ExecutedAt { get; set; }

        public string Comment { get; set; } = string.Empty;

        public Task Task { get; set; } = null!;

        public Member Member { get; set; } = null!;
    }
}
