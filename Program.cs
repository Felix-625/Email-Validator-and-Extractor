using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Email_Validtor_and_Extracctor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            const int emailCount = 5;
            string[] emails = new string[emailCount];

            
            // Get 5 email addresses from the user
            for (int i = 0; i < emailCount; i++)
            {
                Console.Write($"Enter email #{i + 1}: ");
                emails[i] = Console.ReadLine();
            }

            Console.WriteLine("\n=== Results ===");

            foreach (string email in emails)
            {
                // Validation
                if (string.IsNullOrWhiteSpace(email) ||
                    !email.Contains("@") ||
                    !(email.EndsWith(".com") || email.EndsWith(".edu")))
                {
                    Console.WriteLine($"{email}: Invalid email");
                }
                else
                {
                    // Extract username (part before "@")
                    int atIndex = email.IndexOf("@");
                    string username = email.Substring(0, atIndex);
                    Console.WriteLine($"{email}: Valid - Username: {username}");
                }
            }
        }
    }
}
