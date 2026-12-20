using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class Answer
    {
        public int AnswerId { get; set; }
        public int QuestionId { get; set; }
        public string AnswerContent { get; set; }
        bool CorrectAns { get; set; }    }
}
