using System;

namespace DesignPatterns.TemplateMethod {
    public class Chess : Game {
        private int moves = 0;
        private int maxMoves = 5;

        protected override void InitializeGame() {
            Console.WriteLine($"Chess: Initializing {NumPlayers} players.");
        }

        protected override void MakeMove(int player) {
            Console.WriteLine($"Chess: Player {player + 1} makes a move.");
            moves++;
        }

        protected override bool IsGameOver() => moves >= maxMoves;

        protected override void PrintWinner() {
            Console.WriteLine("Chess: Player 2 wins! (simulated)");
        }
    }
}