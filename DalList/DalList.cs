using DalApi;
namespace Dal;

public class DalList : IDal
{
    public IStudent Student => new StudentImplementation();

    public ITest Test => new TestImplementation();

    public IQuestion Question => new QuetionImplementation();

    public IAnswer Answer => new AnswerImplementation();

    public IQuestionExaminee QuestionExaminee => new QuestionExamineeImplementation();



}
