using DalApi;
using System.ComponentModel;
namespace Dal;

internal sealed class DalList : IDal
{
    public IStudent Student => new StudentImplementation();

    public ITest Test => new TestImplementation();

    public IQuestion Question => new QuetionImplementation();

    public IAnswer Answer => new AnswerImplementation();

    public IQuestionExaminee QuestionExaminee => new QuestionExamineeImplementation();

    private static readonly DalList instance = new DalList();

    public static DalList Instance { get => instance; }
    private DalList() { 
    
    }

}
