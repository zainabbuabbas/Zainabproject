using System;

namespace Zainabproject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userName = "guest";
            bool isOperational = true;
            int commandsProcessed = 0;


            Console.WriteLine("Welcom to console app");
            Console.WriteLine("type help to see avilabel commend.\n");


            while (isOperational)

            {
                Console.WriteLine("choose a commend");
                string answer = Console.ReadLine();
                commandsProcessed++;

                if (answer.ToLower() == "HELP".ToLower() )
                {
                    showHelp();
                    commandsProcessed++;
                }
                else if (answer == "Set_name")
                {

                    userName = Setusername();

                    commandsProcessed++;
                }

                else if (answer == "Status")
                {
                    ShowStatus (userName, isOperational, commandsProcessed);

                    commandsProcessed++;

                }

                else if (answer == "Exit")
                {
                    Console.WriteLine($" thank you for using the app ");
                    isOperational = false;
                }
                else { Console.WriteLine("Eroor commend dose't match"); }
            }

        }
        static void showHelp()
        {
            Console.WriteLine("help ,show list of commend");
            Console.WriteLine("set_name ,set a new user name");
            Console.WriteLine("status , show current status");
            Console.WriteLine("exit, exit the program");

        }
        static string Setusername()
        {
            Console.WriteLine("Enter your now username:");
            string Newname = Console.ReadLine();
            Console.WriteLine($"your user newname is {Newname} ");
            return Newname;
        }

        static void ShowStatus(string userName, bool isOperational, int commandsProcessed)
        {
            Console.WriteLine($"UserName: {userName}");
            Console.WriteLine($"isoperational:{isOperational}");
            Console.WriteLine($"commends Processed:{commandsProcessed}");
        }


    }


}


