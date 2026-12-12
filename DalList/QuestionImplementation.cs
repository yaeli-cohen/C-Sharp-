using DalApi;
using DO;
using Tools;
using System.Reflection;


namespace Dal;

internal class QuetionImplementation : IQuestion
{
    public int Create(Question item)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {item.QuestionId} entered to create question function {DateTime.Now}"
                    );

        try
        {
            if (DataSource.questions.Any(q => q.QuestionId == item.QuestionId))
            {
                throw new Exception($"Question with id {item.QuestionId} already exists");
            }

            DataSource.questions.Add(item);
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {item.QuestionId} successfully created question function {DateTime.Now}"
                    );
            return item.QuestionId;

        }
        catch (Exception)
        {

            throw new NotImplementedException();
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {item.QuestionId} failed to create question function {DateTime.Now}"
                    );
        }
    }

    public void Delete(int id)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {id} entered to delete question function {DateTime.Now}"
                    );
        var question = DataSource.questions.FirstOrDefault(a => a.QuestionId == id);
        if (question != null)
        {
            DataSource.questions.Remove(question);
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {id} successfully deleted question function {DateTime.Now}"
                    );
            return;
        }
        var exception = new KeyNotFoundException($"This question didnt found");
        Tools.LogManager.logException(MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "Dal.QuetionImplementation", MethodBase.GetCurrentMethod()?.Name ?? nameof(Delete), exception);
        throw exception;
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {id} failed to delete question function {DateTime.Now}"
                    );
    }

  
    public Question? Read(int id)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {id} entered to read question function {DateTime.Now}"
                    );
        var question = DataSource.questions.FirstOrDefault(a => a.QuestionId == id);
        if (question != null)
        {
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {id} successfully read question function {DateTime.Now}"
                    );
            return question;
        }
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {id} failed to read question function {DateTime.Now}"
                    );
        var exception = new KeyNotFoundException($"This question didnt found");
        Tools.LogManager.logException(MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "Dal.QuetionImplementation", MethodBase.GetCurrentMethod()?.Name ?? nameof(Read), exception);
        throw exception;
    }


    public Question? Read(Func<Question, bool> filter)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question entered to read question function {DateTime.Now}"
                    );

        var question = DataSource.questions.FirstOrDefault(filter);
        if (question != null)
        {
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question successfully read question function {DateTime.Now}"
                    );
            return question;
        }

        var exception = new KeyNotFoundException("No question matches the supplied filter");
        Tools.LogManager.logWriter(MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "Dal.QuetionImplementation", MethodBase.GetCurrentMethod()?.Name ?? nameof(Read), exception.Message);
        throw exception;
    }

    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question entered to read all question function {DateTime.Now}"
                    );
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question successfully read all question function {DateTime.Now}"
                    );
        if (filter == null)
            return [.. DataSource.questions];
        else
            return DataSource.questions.Where(filter).ToList();
    }

    public List<Question> ReadAll()
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question entered to read all question function {DateTime.Now}"
                    );
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question successfully read all question function {DateTime.Now}"
                    );
        return [.. DataSource.questions];
    }






    public void Update(Question item)
    {

        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {item.QuestionId} entered to update question function {DateTime.Now}"
                    );
        var question = DataSource.questions.FirstOrDefault(a => a.QuestionId == item.QuestionId);
        if (question != null)
        {
            DataSource.questions.Remove(question);
            DataSource.questions.Add(item);
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {item.QuestionId} successfully updated question function {DateTime.Now}"
                    );
        }
        else
        {
            var exception = new KeyNotFoundException($"This question didnt found");
            Tools.LogManager.logWriter(MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "Dal.QuetionImplementation", MethodBase.GetCurrentMethod()?.Name ?? nameof(Update), exception.Message);
            throw exception;
        }
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The question {item.QuestionId} failed to update question function {DateTime.Now}"
                    );
    }
}