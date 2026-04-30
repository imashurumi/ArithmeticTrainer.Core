using System;
using System.Collections.Generic;
using System.Text;

namespace ArithmeticTrainer.Core.Models
{
    public class AnswerOption
    {
        public int Id { get; set; }
        public int QuestionId { get; set; }
        public Question? Question { get; set; }
        public string Text { get; set; } = string.Empty;
    }
}
