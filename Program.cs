using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace assignment
{
    public class Program
    {
        public static object Chatbot { get; private set; }

        static void Main(string[] args)
        {
       

            SoundPlayer player = new SoundPlayer(@"C:\Users\Student\source\repos\assignment\mypoegreeting.wav");
            player.Load();
            player.PlaySync();
            Console.WriteLine("sound is playing");
           // Console.ReadLine();
           new ascii_logo();

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\nWelcome to the Cybersecurity Awareness Bot!");
            Console.ResetColor();

            Console.Write("\nPlease enter your name: ");
            string userName = Console.ReadLine();

            while (string.IsNullOrWhiteSpace(userName))
            {
                Console.WriteLine("Name cannot be empty. Please enter your name.");
                userName = Console.ReadLine();
            }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nHello {userName}! How can I help you today?");
            Console.ResetColor();

            chatbot.StartChat(userName);
        }
    }
}
