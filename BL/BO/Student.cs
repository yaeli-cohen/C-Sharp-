using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BO
{
    public class Student

    {
        public int StudentId { get; set; }
        public string StudentName { get; set; }
        public int TestId { get; set; }
        public int? Mark { get; set; }
        public List<QuestionExaminee> QuestionExaminee { get; set; } = new List<QuestionExaminee>();




    }
}
