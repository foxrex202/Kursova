using System;
using System.Collections.Generic;
using Курсова.Data;
using Курсова.Repositories;
using Курсова.Services;
using Курсова.UI;

namespace Курсова
{
    class Program
    {
        static void Main(string[] args)
        {
            var db = new DbContext();
            var accountRepo = new AccountRepository(db);
            var gameRepo = new GameRepository(db);
            var service = new GameService(gameRepo, accountRepo);

            var commands = new Dictionary<string, ICommand>
            {
                { "1", new PlayGameCommand(service) },
                { "2", new HistoryCommand(service) }
            };

            while (true)
            {
                Console.Clear();
                if (service.GetCurrentUser() == null)
                {
                    Console.WriteLine("1. Вхід\n2. Реєстрація\n3. Вихід");
                    var choice = Console.ReadLine();
                    if (choice == "3") return;
                    
                    Console.Write("User: "); var u = Console.ReadLine();
                    Console.Write("Pass: "); var p = Console.ReadLine();
                    
                    if (choice == "1") 
                        if(!service.Login(u, p)) Console.WriteLine("Помилка!");
                    if (choice == "2") service.Register(u, p);
                }
                else
                {
                    Console.WriteLine($"Вітаємо, {service.GetCurrentUser().UserName} (R: {service.GetCurrentUser().Rating})");
                    foreach (var cmd in commands) Console.WriteLine($"{cmd.Key}. {cmd.Value.Description}");
                    Console.WriteLine("3. Вихід");

                    var input = Console.ReadLine();
                    if (input == "3") service.Logout();
                    else if (commands.ContainsKey(input)) commands[input].Execute();
                }
            }
        }
    }
}