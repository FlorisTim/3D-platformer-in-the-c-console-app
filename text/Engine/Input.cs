using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace text
{
    internal class Input
    {
        public static char key = '\0';
        public static ConsoleKey keyInfo;
        public static void CheckKey()
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo pressed = Console.ReadKey(true);

                keyInfo = pressed.Key;
                key = pressed.KeyChar;
            }
        }

        public static bool Key(char c)
        {
            if (key == c)
            {
                keyInfo = ConsoleKey.NumPad0;
                key = '\0';
                return true;
            }
            
            return false;
        }

        public static bool ControlKey(ConsoleKey Key)
        {
            if (keyInfo == Key)
            {
                keyInfo = ConsoleKey.NumPad0;
                key = '\0';
                return true;
            }

            return false;
        }


    }


}
