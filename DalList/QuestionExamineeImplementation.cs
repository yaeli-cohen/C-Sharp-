using DO;
using DalApi;
using System.Reflection;
using Tools;

namespace Dal;

internal class QuestionExamineeImplementation : IQuestionExaminee
{
    public int Create(QuestionExaminee item)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee {item.QuestionId} entered to create question for examinee function {DateTime.Now}"
                    );
        if (DataSource.questionExaminees.Any(qe =>
            qe.StudentId == item.StudentId &&
            qe.TestId == item.TestId &&
            qe.QuestionId == item.QuestionId))
        {
            Tools.LogManager.logWriter(
                   projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                   funcName: MethodBase.GetCurrentMethod().Name,
                   message: $"The question for examinee {item.QuestionId} failed to created question for examinee function {DateTime.Now}"
               );
            throw new Exception("This QuestionExaminee already exists");

        }

        DataSource.questionExaminees.Add(item);
        Tools.LogManager.logWriter(
                    projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                    funcName: MethodBase.GetCurrentMethod().Name,
                    message: $"The question for examinee {item.QuestionId} successfully created question for examinee function {DateTime.Now}"
                );
        return item.QuestionId;

    }
    public void Delete(int id)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee {id} entered to delete question for examinee function {DateTime.Now}"
                    );
        var QuestionExaminee = DataSource.questionExaminees.FirstOrDefault(a => a.StudentId == id);
        if (QuestionExaminee != null)
        {
            DataSource.questionExaminees.Remove(QuestionExaminee);
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee {id} successfully deleted question for examinee function {DateTime.Now}"
                    );
        }
        else
            throw new KeyNotFoundException($"This question for examinee with student id {id} not found");
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee {id} failed to delete question for examinee function {DateTime.Now}"
                    );
    }

    public QuestionExaminee? Read(int id)
    {
        Tools.LogManager.logWriter(
                         projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                         funcName: MethodBase.GetCurrentMethod().Name,
                         message: $"The question for examinee {id} entered to read question for examinee function {DateTime.Now}"
                     );
        var QuestionExaminee = DataSource.questionExaminees.FirstOrDefault(a => a.StudentId == id);
        if (QuestionExaminee != null)
        {
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee {id} successfully read question for examinee function {DateTime.Now}"
                    );
            return QuestionExaminee;
        }
        else
            throw new KeyNotFoundException($"This question for examinee with student id {id} not found");
    }

    public QuestionExaminee? Read(Func<QuestionExaminee, bool> filter)
    {
        Tools.LogManager.logWriter(
                         projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                         funcName: MethodBase.GetCurrentMethod().Name,
                         message: $"The question for examinee entered to read by question for examinee function {DateTime.Now}"
                     );
        var QuestionExaminee = DataSource.questionExaminees.FirstOrDefault(filter);
        if (QuestionExaminee != null)
        {
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee successfully read by question for examinee function {DateTime.Now}"
                    );
            return QuestionExaminee;
        }
        else
            throw new KeyNotFoundException("No question for examinee matches the supplied filter");
    }
    public List<QuestionExaminee> ReadAll()
    {
        Tools.LogManager.logWriter(
                          projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                          funcName: MethodBase.GetCurrentMethod().Name,
                          message: $"The question for examinee entered to read all question for examinee function {DateTime.Now}"
                      );
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee successfully read all question for examinee function {DateTime.Now}"
                    );
        return DataSource.questionExaminees.ToList();
    }

    public List<QuestionExaminee?> ReadAll(Func<QuestionExaminee, bool>? filter = null)
    {
        Tools.LogManager.logWriter(
                          projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                          funcName: MethodBase.GetCurrentMethod().Name,
                          message: $"The question for examinee entered to read all by question for examinee function {DateTime.Now}"
                      );
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee successfully read all by question for examinee function {DateTime.Now}"
                    );
        return filter == null
            ? DataSource.questionExaminees.ToList()
            : DataSource.questionExaminees.Where(filter).ToList();
    }

    public void Update(QuestionExaminee item)
    {
        Tools.LogManager.logWriter(
                         projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                         funcName: MethodBase.GetCurrentMethod().Name,
                         message: $"The question for examinee {item.QuestionId} entered to update question for examinee function {DateTime.Now}"
                     );
        var QuestionExaminee = DataSource.questionExaminees.FirstOrDefault(a => a.StudentId == item.StudentId);
        if (QuestionExaminee != null)
        {
            DataSource.questionExaminees.Remove(QuestionExaminee);
            DataSource.questionExaminees.Add(item);
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question for examinee {item.QuestionId} successfully updated question for examinee function {DateTime.Now}"
                    );
        }
        else
            throw new KeyNotFoundException($"This question for examinee with student id {item.StudentId} not found");
    }
}




