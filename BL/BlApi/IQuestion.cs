using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BO;

namespace BlApi
{
<<<<<<< Updated upstream:BL/BlApi/IQuestion.cs
    public interface IQuestion
    {

=======
    public interface Question
    {
        int Create(Question question); 
           Question? Read(int id); 
        Question? Read(Func<Question, bool> filter); 
        List<Question?> ReadAll(Func<Question, bool>? filter = null); 
        void Update(Question item); 
        void Delete(int id); 
>>>>>>> Stashed changes:BL/BlApi/Question.cs
    }

}

