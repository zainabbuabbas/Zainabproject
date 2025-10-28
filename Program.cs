using System;
using System.Collections.Generic;

namespace Zainabproject
{
    // ICommand.cs
    public interface ICommand
    {
        string Name { get; }
        void Execute(CommandCenter center);
    }
    // HelpCommand.cs
    public class HelpCommand : ICommand
    {
        public string Name => "help";

        public void Execute(CommandCenter center)
        {
            Console.WriteLine("Available commands:");
            foreach (var cmd in center.AvailableCommands)
            {
                Console.WriteLine($"- {cmd}");
            }
        }
    }

    // StatusCommand.cs
    public class StatusCommand : ICommand
    {
        public string Name => "status";

        public void Execute(CommandCenter center)
        {
            Console.WriteLine($"System status: Name = {center.Name}");
        }
    }

    // SetNameCommand.cs
    public class SetNameCommand : ICommand
    {
        public string Name => "set_name";

        public void Execute(CommandCenter center)
        {
            Console.Write("Enter new name: ");
            string newName = Console.ReadLine() ?? string.Empty;
            center.Name = newName;
            Console.WriteLine($"Name set to '{center.Name}'.");
        }
    }
// CommandCenter.cs
using System;
using System.Collections.Generic;

public class CommandCenter
    {
        private readonly Dictionary<string, ICommand> _commands;

        public string Name { get; set; } = "Default";

        public IEnumerable<string> AvailableCommands => _commands.Keys;

        public CommandCenter()
        {
            _commands = new Dictionary<string, ICommand>
        {
            { "help", new HelpCommand() },
            { "status", new StatusCommand() },
            { "set_name", new SetNameCommand() }
        };
        }

        public void Run()
        {
            while (true)
            {
                Console.Write("\nEnter command (or 'exit' to quit): ");
                string input = Console.ReadLine()?.Trim().ToLower() ?? "";

                if (input == "exit") break;

                if (_commands.TryGetValue(input, out ICommand command))
                {
                    command.Execute(this); // 🔹 Polymorphism in action
                }
                else
                {
                    Console.WriteLine("Unknown command. Type 'help' for a list of commands.");
                }
            }
        }
    }
    // Program.cs
    class Program
    {
        static void Main(string[] args)
        {
            CommandCenter center = new CommandCenter();
            center.Run();
        }
    }



}


