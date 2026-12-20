using System;
using System.Collections.Generic;
using System.Text;
using BO;

namespace BlApi
{
    public interface ITest
    {
  
        
       int Create(Test test);
        Test? Read(int id);
        Test? Read(Func<Test, bool> filter);
        List<Test?> ReadAll(Func<Test, bool>? filter = null);
        void Update(Test item);
        void Delete(int id);
    }





}
