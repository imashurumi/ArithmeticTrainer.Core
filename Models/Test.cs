using System;
using System.Collections.Generic;
using System.Text;

namespace ArithmeticTrainer.Core.Models
{
    public class Test
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; }
        public DateTime CreateAt { get; set; } = DateTime.Now;

        public List<Question> Questions { get; set; } = new();
        public int QuestionCount => Questions?.Count ?? 0;
    }
}
