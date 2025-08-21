using System;

namespace DesignPatterns.TemplateMethod {
    public class Monopoly : Game {
        private int turns = 0;
        private int maxTurns = 10;

        protected override void InitializeGame() {
            Console.WriteLine($"Monopoly: Initializing {NumPlayers} players.");
        }

        protected override void MakeMove(int player) {
            Console.WriteLine($"Monopoly: Player {player + 1} takes a turn.");
            turns++;
        }

        protected override bool IsGameOver() => turns >= maxTurns;

        protected override void PrintWinner() {
            Console.WriteLine("Monopoly: Player 1 wins! (simulated)");
        }
    }
}