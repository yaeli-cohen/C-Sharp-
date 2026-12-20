using DalApi;
using DO;
//using Tools;
using System.Reflection;


namespace DalTest;

public class Program
{
<<<<<<< HEAD
    private static readonly IDal s_dal =DalApi.Factory.Get;
=======
    private static readonly IDal s_dal = DalApi.Factory.Get;
>>>>>>> d6864fa79f7660e15890b2449e5de72885dd60fc
    public static void Main(string[] args)
    {
        Initialization.Initialize();
        MainMenu();

    }

    public static void MainMenu()
    {
        int route;
        do
        {
            Console.WriteLine("Main Menu");
            Console.WriteLine("1. Student Menu");
            Console.WriteLine("2. Test Menu");
            Console.WriteLine("3. Question Menu");
            Console.WriteLine("4. Answer Menu");
            Console.WriteLine("5. Question Examinee Menu");
            Console.WriteLine("6. Clear Log Folder");
            Console.WriteLine("0. Exit");
            route = int.Parse(Console.ReadLine());
            switch (route)
            {
                case 0:
                    return;
                case 1:
                    StudentMenu();
                    break;
                case 2:
                    TestMenu();
                    break;
                case 3:
                    QuestionMenu();
                    break;
                case 4:
                    AnswerMenu();
                    break;
                case 5:
                    QuestionExamineeMenu();
                    break;
                case 6:
                    Tools.LogManager.cleanLogFolders();
                    break;

                default:
                    Console.WriteLine("invalid choice, please try again");
                    break;

            }
        } while (route != 0);
    }
    //========================================
    public static void StudentMenu()
    {
        int route;
        do
        {
            Console.WriteLine("Student Menu");
            Console.WriteLine("1. Add Student");
            Console.WriteLine("2. Update Student");
            Console.WriteLine("3. Read Student by ID");
            Console.WriteLine("4. Read All Students");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("0. Back to Main Menu");
            route = int.Parse(Console.ReadLine());
            switch (route)
            {
                case 0:
                    return;
                case 1:
                    AddStudent();
                    break;
                case 2:
                    UpdateStudent();
                    break;
                case 3:
                    Read(s_dal.Student);
                    break;
                case 4:
                    ReadAll(s_dal.Student);
                    break;
                case 5:
                    Delete(s_dal.Student);
                    break;
                default:
                    Console.WriteLine("invalid choice, please try again");
                    break;
            }
        } while (route != 0);



    }

    //============================================
    public static void QuestionMenu()
    {
        int route;
        do
        {
            Console.WriteLine("Question Menu");
            Console.WriteLine("1. Add Question");
            Console.WriteLine("2. Update Question");
            Console.WriteLine("3. Read Question by ID");
            Console.WriteLine("4. Read All Questions");
            Console.WriteLine("5. Delete Question");
            Console.WriteLine("0. Back to Main Menu");
            route = int.Parse(Console.ReadLine());
            switch (route)
            {
                case 0:
                    return;
                case 1:
                    AddQuestion();
                    break;
                case 2:
                    UpdateQuestion();
                    break;
                case 3:
                    Read(s_dal.Question);
                    break;
                case 4:
                    ReadAll(s_dal.Question);
                    break;
                case 5:
                    Delete(s_dal.Question);
                    break;
                default:
                    Console.WriteLine("invalid choice, please try again");
                    break;
            }
        } while (route != 0);



    }


    //=============================================
    public static void AnswerMenu()
    {
        int route;
        do
        {
            Console.WriteLine("Answer Menu");
            Console.WriteLine("1. Add Answer");
            Console.WriteLine("2. Update Answer");
            Console.WriteLine("3. Read Answer by ID");
            Console.WriteLine("4. Read All Answers");
            Console.WriteLine("5. Delete Answer");
            Console.WriteLine("0. Back to Main Menu");
            route = int.Parse(Console.ReadLine());
            switch (route)
            {
                case 0:
                    return;
                case 1:
                    AddAnswer();
                    break;
                case 2:
                    UpdateAnswer();
                    break;
                case 3: // Read Student by ID
                    try
                    {
                        Read<Student>(s_dal.Student);
                    }
                    catch (IdNotFoundExeception ex)
                    {

                        //   File.AppendAllText(Tools.logRoute, $"שגיאה: {ex.Message}\n");

                        Console.WriteLine($"שגיאה: {ex.Message}");
                    }
                    catch (InvalidFieldsExeception ex)
                    {

                        //   File.AppendAllText(Tools.logRoute, $"שגיאה: {ex.Message}\n");

                        Console.WriteLine($"שגיאה: {ex.Message}");
                    }
                    break;

                case 4: // Read All Students
                    try
                    {
                        ReadAll(s_dal.Student);
                    }
                    catch (Exception ex)
                    {

                        //   File.AppendAllText(Tools.logRoute, $"שגיאה: {ex.Message}\n");

                        Console.WriteLine($"שגיאה: {ex.Message}");
                    }
                    break;

                case 5: // Delete Student
                    try
                    {
                        Delete(s_dal.Student);
                    }
                    catch (IdNotFoundExeception ex)

                    {
                        // file.appendAllText(Tools.logRoute, $"שגיאה: {ex.Message}\n");



                        Console.WriteLine($"שגיאה: {ex.Message}");
                    }
                    catch (InvalidFieldsExeception ex)
                    {

                        //   File.AppendAllText(Tools.logRoute, $"שגיאה: {ex.Message}\n");

                        Console.WriteLine($"שגיאה: {ex.Message}");
                    }
                    break;
                default:
                    Console.WriteLine("invalid choice, please try again");
                    break;

            }
        } while (route != 0);

    }
    //===================================================

    public static void TestMenu()
    {
        int route;
        do
        {
            Console.WriteLine("Test Menu");
            Console.WriteLine("1. Add Test");
            Console.WriteLine("2. Update Test");
            Console.WriteLine("3. Read Test by ID");
            Console.WriteLine("4. Read All Tests");
            Console.WriteLine("5. Delete Test");
            Console.WriteLine("0. Back to Main Menu");
            route = int.Parse(Console.ReadLine());
            switch (route)
            {
                case 0:
                    return;
                case 1:
                    AddTest();
                    break;
                case 2:
                    UpdateTest();
                    break;
                case 3:
                    Read(s_dal.Test);
                    break;
                case 4:
                    ReadAll(s_dal.Test);
                    break;
                case 5:
                    Delete(s_dal.Test);
                    break;
                default:
                    Console.WriteLine("invalid choice, please try again");
                    break;
            }
        } while (route != 0);

    }

    //=================================================
    public static void QuestionExamineeMenu()
    {
        int route;
        do
        {
            Console.WriteLine("QuestionExaminee Menu");
            Console.WriteLine("1. Add QuestionExaminee");
            Console.WriteLine("2. Update QuestionExaminee");
            Console.WriteLine("3. Read QuestionExaminee by Student ID");
            Console.WriteLine("4. Read All QuestionExaminees");
            Console.WriteLine("5. Delete QuestionExaminee");
            Console.WriteLine("0. Back to Main Menu");
            route = int.Parse(Console.ReadLine());
            switch (route)
            {
                case 0:
                    return;
                case 1:
                    AddQuestionExaminee();
                    break;
                case 2:
                    UpdateQuestionExaminee();
                    break;
                case 3:
                    Read(s_dal.QuestionExaminee);
                    break;
                case 4:
                    ReadAll(s_dal.QuestionExaminee);
                    break;
                case 5:
                    Delete(s_dal.QuestionExaminee);
                    break;
                default:
                    Console.WriteLine("invalid choice, please try again");
                    break;

            }
        } while (route != 0);


    }


    public static void Read<T>(ICrud<T> s_dal) where T : class
    {
        try
        {
            Console.WriteLine("Enter ID to read:");
            int id = int.Parse(Console.ReadLine());
            var item = s_dal.Read(id);
            Console.WriteLine(item?.ToString() ?? "Item not found.");
        }
        catch (Exception ex)
        {
            Tools.LogManager.logException(
                MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? nameof(Program),
                nameof(Read),
                ex);
            Console.WriteLine($"Error reading item: {ex.Message}");
        }
    }


    public static void ReadAll<T>(ICrud<T> s_dal) where T : class
    {
        var items = s_dal.ReadAll();
        if (items == null)
        {
            Console.WriteLine("No items found.");
            return;
        }

        foreach (var item in items)
        {
            Console.WriteLine(item.ToString());
        }
    }

    public static void Delete<T>(ICrud<T> s_dal) where T : class
    {
        Console.WriteLine("Enter ID to delete:");
        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            throw new InvalidFieldsExeception("Invalid ID format entered.");
        }

        s_dal.Delete(id);
        Console.WriteLine("Item deleted successfully.");
    }
    public static void AddStudent()
    {

        Console.WriteLine("Enter Student ID:");
        int id = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Student Name:");
        string name = Console.ReadLine();
        Console.WriteLine("Enter Test ID:");
        int testId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Mark:");
        int Mark = int.Parse(Console.ReadLine());
        var student = new Student(id, name, testId, Mark);
        try {
            s_dal.Student.Create(student);
            Console.WriteLine("Student added successfully.");
        } catch (Exception ex)
        {
            Console.WriteLine($"Error adding student: {ex.Message}");
        }
    }

    public static void UpdateStudent()

    {
        Console.WriteLine("Enter Student ID to update:");
        int id = int.Parse(Console.ReadLine());
        var student = s_dal.Student.Read(id);
        if (student == null)
        {
            Console.WriteLine("Student not found.");
            return;
        }
        Console.WriteLine($"Current Name: {student.StudentName}, Current Test ID: {student.TestId}, Current Mark: {student.Mark}");
        Console.WriteLine("Enter new Name :");
        string name = Console.ReadLine();

        Console.WriteLine("Enter new Test ID: ");
        int testIdInput = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter new Mark:");
        int markInput = int.Parse(Console.ReadLine());

        Student s = new Student(id, name, testIdInput, markInput);

        try
        {
            s_dal.Student.Update(s);
            Console.WriteLine("Student updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating student: {ex.Message}");
        }
    }


    public static void AddQuestion()
    {
        Console.WriteLine("Enter Question ID:");
        int id = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Question Subject (MATH, ENGLISH, TECHNOLOGY):");
        string subjectInput = Console.ReadLine();
        if (!Enum.TryParse(subjectInput, true, out TestSubject subject))
        {
            Console.WriteLine("Invalid subject. Please enter MATH, ENGLISH, or TECHNOLOGY.");
            return;
        }
        Console.WriteLine("Enter Question Content:");
        string content = Console.ReadLine();
        Console.WriteLine("Enter Right Answer ID:");
        int rightAns = int.Parse(Console.ReadLine());
        var question = new Question(id, subject, content, rightAns);
        try
        {
            s_dal.Question.Create(question);
            Console.WriteLine("Question added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding question: {ex.Message}");
        }
    }

    public static void UpdateQuestion()
    {
        Console.WriteLine("Enter Question ID to update:");
        int id = int.Parse(Console.ReadLine());
        var question = s_dal.Question.Read(id);
        if (question == null)
        {
            Console.WriteLine("Question not found.");
            return;
        }
        Console.WriteLine($"Current Subject: {question.Subject}, Current Content: {question.QuestionContent}, Current Right Answer ID: {question.RightAns}");
        Console.WriteLine("Enter new Subject (MATH, ENGLISH, TECHNOLOGY):");
        string subjectInput = Console.ReadLine();
        if (!Enum.TryParse(subjectInput, true, out TestSubject subject))
        {
            Console.WriteLine("Invalid subject. Please enter MATH, ENGLISH, or TECHNOLOGY.");
            return;
        }
        Console.WriteLine("Enter new Content:");
        string content = Console.ReadLine();
        Console.WriteLine("Enter new Right Answer ID:");
        int rightAns = int.Parse(Console.ReadLine());
        Question q = new Question(id, subject, content, rightAns);
        try
        {
            s_dal.Question.Update(q);
            Console.WriteLine("Question updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating question: {ex.Message}");
        }
    }
    
    public static void AddAnswer()
    {
        Console.WriteLine("Enter Answer ID:");
        int id = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Question ID:");
        int questionId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Answer Content:");
        string content = Console.ReadLine();
        var answer = new Answer(id, questionId, content);
        try
        {
            s_dal.Answer.Create(answer);
            Console.WriteLine("Answer added successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error adding answer: {ex.Message}");
        }
    }
    public static void UpdateAnswer()
    {
        Console.WriteLine("Enter Answer ID to update:");
        int id = int.Parse(Console.ReadLine());
        var answer = s_dal.Answer.Read(id);
        if (answer == null)
        {
            Console.WriteLine("Answer not found.");
            return;
        }
        Console.WriteLine($"Current Question ID: {answer.QuestionId}, Current Content: {answer.AnswerContent}");
        Console.WriteLine("Enter new Question ID:");
        int questionId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter new Content:");
        string content = Console.ReadLine();
        Answer a = new Answer(id, questionId, content);
        try
        {
            s_dal.Answer.Update(a);
            Console.WriteLine("Answer updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating answer: {ex.Message}");
        }
    }
    public static void AddTest()
    {
        Console.WriteLine("Enter ");
    }
    public static void UpdateTest()
    {
    Console.WriteLine("Enter Test ID to update:");
        int id = int.Parse(Console.ReadLine());
        var test = s_dal.Test.Read(id);
        if (test == null)
        {
            Console.WriteLine("Test not found.");
            return;
        }
        Console.WriteLine($"Current Subject: {test.Subject}, Current Duration: {test.AmountQuestion}");
        Console.WriteLine("Enter new Subject (MATH, ENGLISH, TECHNOLOGY):");
        string subjectInput = Console.ReadLine();
        if (!Enum.TryParse(subjectInput, true, out TestSubject subject))
        {
            Console.WriteLine("Invalid subject. Please enter MATH, ENGLISH, or TECHNOLOGY.");
            return;
        }
        Console.WriteLine("Enter new Test Date (yyyy-MM-dd):");
        DateTime time= DateTime.Parse(Console.ReadLine());
        Console.WriteLine("Enter new amount questions:");
        int duration = int.Parse(Console.ReadLine());
        Test t = new Test(id, subject,time, duration);
        try
        {
            s_dal.Test.Update(t);
            Console.WriteLine("Test updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating test: {ex.Message}");
        }
    }
    public static void AddQuestionExaminee()
    {
        Console.WriteLine("Enter Student ID:");
        int studentId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Test ID:");
        int testId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Question ID:");
        int questionId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter Chosen Answer ID:");
        int chosenAnswerId = int.Parse(Console.ReadLine());
        var questionExaminee = new QuestionExaminee(studentId, testId, questionId, chosenAnswerId);
        try
        {
            s_dal.QuestionExaminee.Create(questionExaminee);
            Console.WriteLine("QuestionExaminee added successfully.");
        }
        catch (Exception ex)
        {


            Console.WriteLine($"Error adding QuestionExaminee: {ex.Message}");
        }
    }



    public static void UpdateQuestionExaminee()
    {
        Console.WriteLine("Enter Student ID to update:");
        int studentId = int.Parse(Console.ReadLine());
        var questionExaminee = s_dal.QuestionExaminee.Read(studentId);
        if (questionExaminee == null)
        {
            Console.WriteLine("QuestionExaminee not found.");
            return;
        }
        Console.WriteLine("Enter new Test ID:");
        int testId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter new Question ID:");
        int questionId = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter new Chosen Answer ID:");
        int chosenAnswerId = int.Parse(Console.ReadLine());
        QuestionExaminee q = new QuestionExaminee(studentId, testId, questionId, chosenAnswerId);
        try
        {
            s_dal.QuestionExaminee.Update(q);
            Console.WriteLine("QuestionExaminee updated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error updating QuestionExaminee: {ex.Message}");


        }

    }
}







