using System;
using System.Collections.Generic;
using System.Text;

namespace CPUFramework
{
    public class CPUDevException : Exception
    {
        public CPUDevException(string ? message, Exception? innerexception):base(message, innerexception)
        {
            
        }
    }
}
