using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using  BO;

namespace BlApi
{
    public interface IStudent
    {

        int Create(Student s); //Creates new entity object in DAL
        Student Read(int id); //Reads entity object by its ID
        Student Read(Func<Student, bool> filter); // stage 2
        List<Student> ReadAll(Func<Student, bool>? filter = null); //stage 1 only, Reads all entity objects
        void Update(Student s); //Updates entity object
        void Delete(int id); //Deletes an object by its Id


        public List<Question> StartTest(Student s);

    } 
        List<Test?> GetTestsForStudent(int studentId);

        int CheckTest(int testId, int studentId, List<int> answers);

    }
}
