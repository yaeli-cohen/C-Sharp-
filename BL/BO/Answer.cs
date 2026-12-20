using System;
using System.Collections.Generic;
using System.Text;

namespace BO
{
    public class Answer
    {
        public int IdAnswer { get; set; }
        public int idQuestion { get; set; }
        public string AnswerContent { get; set; }
        bool correctAns { get; set; }    }
}
