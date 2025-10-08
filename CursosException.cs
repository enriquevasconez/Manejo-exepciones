using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace excepciones
{   

    //Exepciones personalizadas
    public class CursosException : Exception
    {
        public CursosException(string mensaje) : base(mensaje) 
        { 
         
        }
    }
}
