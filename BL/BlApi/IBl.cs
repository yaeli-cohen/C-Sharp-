using System;
using System.Collections.Generic;
using System.Text;

namespace BlApi
{
    public interface IBl
    {
        IAnswer Answer { get; }
        ITest Test { get; }
        IQuestionExaminee QuestionExaminee { get; }
    }
}
