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

<<<<<<< Updated upstream


    } 
=======
        List<Test?> GetTestsForStudent(int studentId);

        int CheckTest(int testId, int studentId, List<int> answers);

    }
>>>>>>> Stashed changes
}
