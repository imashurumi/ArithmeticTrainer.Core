using ArithmeticTrainer.Core.Enum;
using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace ArithmeticTrainer.Core.Models
{
    public class Question
    {
        public int Id { get; set; }
        public int TestId { get; set; }
        public string Text { get; set; } = string.Empty;
        public Test? Test { get; set; }
        public string CorrectAnswer { get; set; } = string.Empty;
        public OperationType OperationType { get; set; }
        public List<AnswerOption> AnswerOptions { get; set; } = new();
    }
}
