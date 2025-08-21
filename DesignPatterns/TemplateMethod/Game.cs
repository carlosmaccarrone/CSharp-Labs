using System;

namespace DesignPatterns.TemplateMethod {
    // Abstract base class for turn-based games
    public abstract class Game {
        protected int NumPlayers;

        // Abstract methods to be implemented by concrete games
        protected abstract void InitializeGame();
        protected abstract void MakeMove(int player);
        protected abstract bool IsGameOver();
        protected abstract void PrintWinner();

        // Template Method: defines the skeleton of the game flow
        public void Play(int numPlayers) {
            NumPlayers = numPlayers;
            InitializeGame();

            int currentPlayer = 0;
            while (!IsGameOver()) {
                MakeMove(currentPlayer);
                currentPlayer = (currentPlayer + 1) % NumPlayers;
            }

            PrintWinner();
        }
    }
}