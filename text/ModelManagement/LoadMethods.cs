using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace text.ModelManagement
{
    internal class LoadMethods
    {                     
        public static bool VerifyFileName(string file,string expectedExtention)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            if (!File.Exists(file))
            {
                Console.WriteLine($"Can't load {file}");
                Console.WriteLine($"{file} does not exist");
                return false;
            }
            if (!file.EndsWith(expectedExtention, StringComparison.OrdinalIgnoreCase))
            {
                Console.WriteLine($"Can't load {file}");
                Console.WriteLine($"Expected {file} to have extention \"{expectedExtention}\"");
                return false;
            }
            Console.ForegroundColor = ConsoleColor.Yellow;  
            return true;
        }
    }
}
