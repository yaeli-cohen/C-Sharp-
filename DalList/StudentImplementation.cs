using DalApi;
using DO;
using System.Reflection;
using Tools;

namespace Dal;

internal class StudentImplementation : IStudent
{


    public  long uniqCodeForStudent(int studentId, int testId)
    {
        return long.Parse($"{studentId:D8}{testId:D4}");
    }
    

    public int Create(Student item)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {item.StudentId} entered to update student function {DateTime.Now}"
                    );
        foreach (var i in DataSource.Students)
        {
            if (i.StudentId == item.StudentId)
                throw new Exception("this Id already exists");
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {item.StudentId} failed to create student function {DateTime.Now}"
                    );
        }
        DataSource.Students.Add(item);
        long code =uniqCodeForStudent(item.StudentId, item.TestId);
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {item.StudentId} successfully created student function {DateTime.Now}"
                    );
        return item.StudentId;
    }

    public void Delete(int id)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {id} entered to delete student function {DateTime.Now}"
                    );
        var student = DataSource.Students.FirstOrDefault(a => a.StudentId == id);
        if (student != null)
        {
            DataSource.Students.Remove(student);

            Tools.LogManager.logWriter(
                                    projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                                    funcName: MethodBase.GetCurrentMethod().Name,
                                    message: $"The student {id} successfully deleted student function {DateTime.Now}"
                                );
            return;
        }
        throw new KeyNotFoundException($"This student didnt found");
        Tools.LogManager.logWriter(
                         projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                         funcName: MethodBase.GetCurrentMethod().Name,
                         message: $"The student {id} failed to delete student function {DateTime.Now}"
                     );

    }

    public Student? Read(int id)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {id} entered to read student function {DateTime.Now}"
                    );
        var student = DataSource.Students.FirstOrDefault(a => a.StudentId == id);
        if (student != null)
        {
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {id} successfully read student function {DateTime.Now}"
                    );
            return student;
        }

        var exception = new KeyNotFoundException($"This student wasnt found");
        Tools.LogManager.logException(MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "Dal.StudentImplementation", MethodBase.GetCurrentMethod()?.Name ?? nameof(Read), exception);
        throw exception;
    }

    public Student? Read(Func<Student, bool> filter)
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student  entered to read student function {DateTime.Now}"
                    );
        
        var student = DataSource.Students.FirstOrDefault(filter);
        if (student != null)
        {
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student successfully read student function {DateTime.Now}"
                    );
            return student;
        }

        return DataSource.Students.FirstOrDefault(filter);
    }





    public List<Student> ReadAll()
    {
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student entered to read all student function {DateTime.Now}"
                    );
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student successfully read all student function {DateTime.Now}"
                    );
        return DataSource.Students.ToList();

        
    }



    public List<Student?> ReadAll(Func<Student, bool>? filter = null)
    {
        Tools.LogManager.logWriter(
                               projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                               funcName: MethodBase.GetCurrentMethod().Name,
                               message: $"The student entered to read all student function {DateTime.Now}"
                           );
        List<Student> list;
        if (filter == null)
        {
            list = DataSource.Students;
        }
        else
        {
            list = DataSource.Students.Where(filter).ToList();
        }
        Tools.LogManager.logWriter(
                 projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                 funcName: MethodBase.GetCurrentMethod().Name,
                 message: $"The student successfully read all function {DateTime.Now}"
             );
        return list;
    }



    public void Update(Student item)
    {
        Tools.LogManager.logWriter(
                                projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                                funcName: MethodBase.GetCurrentMethod().Name,
                                message: $"The student {item.StudentId} entered to update student function {DateTime.Now}"
                            );
        var student = DataSource.Students.FirstOrDefault(a => a.StudentId == item.StudentId);
        if (student != null)
        {

            DataSource.Students.Remove(student);
            DataSource.Students.Add(item);
            Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {item.StudentId} successfully updated student function {DateTime.Now}"
                    );
        }
        else throw new KeyNotFoundException($"This student didnt found");
        Tools.LogManager.logWriter(
                        projectName: MethodBase.GetCurrentMethod().DeclaringType.FullName,
                        funcName: MethodBase.GetCurrentMethod().Name,
                        message: $"The student {item.StudentId} failed to update student function {DateTime.Now}"
                    );

    }
}
