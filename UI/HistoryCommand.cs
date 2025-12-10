using System;
using Курсова.Services;

namespace Курсова.UI
{
    public class HistoryCommand : ICommand
    {
        private readonly GameService _service;
        public string Description => "Переглянути історію";

        public HistoryCommand(GameService service)
        {
            _service = service;
        }

        public void Execute()
        {
            var history = _service.GetMyHistory();
            Console.WriteLine("\n--- Історія Ігор ---");
            foreach (var game in history)
            {
                Console.WriteLine($"[{game.DatePlayed}] {game.Result} ({game.RatingChange})");
            }
            Console.ReadKey();
        }
    }
}