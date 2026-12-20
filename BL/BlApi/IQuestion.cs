using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BO;

namespace BlApi
{
    public interface IQuestion
    {

    
        int Create(Question question); 
           Question? Read(int id); 
        Question? Read(Func<Question, bool> filter); 
        List<Question?> ReadAll(Func<Question, bool>? filter = null); 
        void Update(Question item); 
        void Delete(int id); 
    }

}

