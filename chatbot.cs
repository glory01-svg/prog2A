using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace assignment
{
    public class chatbot
    {
        public static void StartChat(string username)
        {
            while (true)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("\nYou: ");
                Console.ResetColor();

                string input = Console.ReadLine().ToLower();

                if (string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine("I did not understand that. Could you rephrase?");
                    continue;
                }

                if (input.Contains("how are you"))
                {
                    Console.WriteLine($"Bot: I'm good {username}! Ready to help you stay safe online.");
                }
                else if (input.Contains("purpose"))
                {
                    Console.WriteLine("Bot: My purpose is to help you learn about cybersecurity and staying safe online.");
                }
                else if (input.Contains("what can i ask"))
                {
                    Console.WriteLine("Bot: You can ask me about password safety, phishing, or safe browsing.");
                }
                else if (input.Contains("password"))
                {
                    Console.WriteLine("Bot: Always use strong passwords with letters, numbers, and symbols.");
                }
                else if (input.Contains("phishing"))
                {
                    Console.WriteLine("Bot: Phishing is when attackers trick you into revealing personal information through fake emails or websites.");
                }
                else if (input.Contains("safe browsing"))
                {
                    Console.WriteLine("Bot: Always check website URLs and avoid clicking suspicious links.");
                }
                else if (input.Contains("exit"))
                {
                    Console.WriteLine("Bot: Goodbye! Stay safe online.");
                    break;
                }
                else
                {
                    Console.WriteLine("Bot: I didn’t quite understand that. Could you rephrase?");
                }
            }
        }
    }
}

