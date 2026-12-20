using DO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Question
    {

        public int QuestionId { get; set; }

        public TestSubject Subject { get; set; }

        public string QuestionContent { get; set; }

        public int RightAns { get; set; }

        public List<Answer> Answers { get; set; } = new List<Answer>();




)

    }

        
    }



