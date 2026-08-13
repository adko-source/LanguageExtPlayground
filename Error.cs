using System;
using System.Collections.Generic;
using System.Text;

namespace LanguageExtPlayground
{
    
    internal class Error(string message)
    {
        // Primary constructor
        public string Message => message;
    }
}
