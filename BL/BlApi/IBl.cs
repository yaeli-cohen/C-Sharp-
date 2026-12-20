using DalApi;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlApi
{
    public interface IBl
    {

        IStudent Student { get; }
        DalApi.IQuestion Question { get; }
        IAnswer Answer { get; }
        ITest Test { get; }
        IQuestionExaminee QuestionExaminee { get; }
    }
}
