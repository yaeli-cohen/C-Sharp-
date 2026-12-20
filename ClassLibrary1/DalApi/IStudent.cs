using DO;

namespace DalApi;

public interface IStudent : ICrud<Student>
{

    public  long uniqCodeForStudent(int studentId, int testId);

}
