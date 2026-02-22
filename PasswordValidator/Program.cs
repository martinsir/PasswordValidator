using System.Collections;
using System.ComponentModel.DataAnnotations;
using System.Numerics;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PasswordGenerator
{
    internal class Program
    {
        private static void Main(string[] args)
        {

            Console.WriteLine("Hello, Password VALIDATOR!");
            Console.WriteLine(@"

 ____   ____  _______  ___       ___  ______   _______  _______   _______  ______   
|    | |    ||   _   ||   |     |   ||      | |   _   ||_     _||       ||    _ |  
|    |_|    ||  |_|  ||   |     |   ||  _    ||  |_|  |  |   |  |       ||   | ||  
|           ||       ||   |     |   || | |   ||       |  |   |  |   _   ||   |_||_ 
|           ||       ||   |___  |   || |_|   ||       |  |   |  |  |_|  ||    __  |
 \         / |   _   ||       | |   ||       ||   _   |  |   |  |       ||   |  | |
  \_______/  |__| |__||_______| |___||______| |__| |__|  |___|  |_______||___|  |_|
       ______
    <((((((\\\
    /      . }\
    ;--..--._|}
 (\ '--/\--'  )
  \\ | '-'  :'| 
   \\ . -==- . -|
    \\ \.__.' \--._
    [\\          .--|
    // ___/'--.   \ \\
");


            string password = Console.ReadLine();
            Console.Write("Enter password: ");
            string grade = PasswordValidator(password);
            Console.WriteLine($"Password grade: {grade}");



            /*
            Length check 12-64
            At least one uppercase
            At least one lowercase
            At least one digit
            At least one letter
            At least none-letter and non digit -special character
            No 4 Repeating Characters in a row BBBB or 3333
            No Sequential numbers 1234 5678 - numbers increasing by 1 4 in a row
            Then Grade the code between green, yellow and red fails rules
             */

        }//END MAIN

        public static string PasswordValidator(string password)
        {

            bool lengthOk = CheckLength(password);
            bool hasUpper = HasUppercase(password);
            bool hasLower = HasLowercase(password);
            bool hasDigit = HasDigit(password);
            bool hasLetter = HasLetter(password);
            bool hasSpecial = HasSpecialChar(password);

            bool hasRepeats = HasRepeatingChars(password);
            bool hasSeqNumbers = HasSequentialNumbers(password);

            string grade;
            // Check required rules
            if (!(lengthOk && hasUpper && hasLower && hasDigit && hasLetter && hasSpecial))
            {
                grade = "Red";
                Console.ForegroundColor = ConsoleColor.Red;
            }
            // Downgrade conditions
            else if (hasRepeats || hasSeqNumbers)
            {
                grade = "Yellow";
                Console.ForegroundColor = ConsoleColor.Yellow;
            }
            else
            {
                grade = "Green";
                Console.ForegroundColor = ConsoleColor.Green;
            }

            Console.WriteLine($"Password grade: {grade}");
            Console.ResetColor();
            return password;
        }//End Validator

        //some lambda shenanigans 
        static bool CheckLength(string pwd)
        {
            return pwd.Length >= 12 && pwd.Length <= 64;
        }
        static bool HasUppercase(string pwd)
        {
            foreach (char c in pwd)
                if (char.IsUpper(c)) return true;
            return false;
        }
        static bool HasLowercase(string pwd)
        {
            foreach (char c in pwd)
                if (char.IsLower(c)) return true;
            return false;
        }
        static bool HasDigit(string pwd)
        {
            foreach (char c in pwd)
                if (char.IsDigit(c)) return true;
            return false;
        }
        static bool HasLetter(string pwd)
        {
            foreach (char c in pwd)
                if (char.IsLetter(c)) return true;
            return false;
        }
        static bool HasSpecialChar(string pwd)
        {
            foreach (char c in pwd)
                if (!char.IsLetterOrDigit(c)) return true;
            return false;
        }
        static bool HasRepeatingChars(string pwd)
        {
            if (pwd.Length < 4) return false;

            for (int i = 0; i <= pwd.Length - 4; i++)
            {
                if (pwd[i] == pwd[i + 1] &&
                    pwd[i] == pwd[i + 2] &&
                    pwd[i] == pwd[i + 3])
                    return true; // found 4 repeating chars
            }

            return false;
        }

        static bool HasSequentialNumbers(string pwd)
        {
            if (pwd.Length < 4) return false;

            for (int i = 0; i <= pwd.Length - 4; i++)
            {
                // Only consider digits
                if (char.IsDigit(pwd[i]) && char.IsDigit(pwd[i + 1]) &&
                    char.IsDigit(pwd[i + 2]) && char.IsDigit(pwd[i + 3]))
                {
                    int n1 = pwd[i] - '0';
                    int n2 = pwd[i + 1] - '0';
                    int n3 = pwd[i + 2] - '0';
                    int n4 = pwd[i + 3] - '0';

                    if (n2 == n1 + 1 && n3 == n2 + 1 && n4 == n3 + 1)
                        return true; // sequential number found
                }
            }

            return false;
        }
    }

}