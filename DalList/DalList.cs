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

<<<<<<< HEAD
    private DalList()
    {

    }
=======
    private static readonly DalList instance = new DalList();
>>>>>>> d6864fa79f7660e15890b2449e5de72885dd60fc

    public static DalList Instance { get => instance; }
    private DalList() { 
    
    }


    private static readonly DalList instance = new DalList();

    public static  DalList Instance { get => instance; }
}
