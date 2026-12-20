using BlApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation
{
    internal class Bl : IBl
    {
     
     public IStudent Student => new StudentImplementation();
        public IQuestion Question => new QuestionImplenentation();
        public ITest Test => new TestImplementation();


    }
}
