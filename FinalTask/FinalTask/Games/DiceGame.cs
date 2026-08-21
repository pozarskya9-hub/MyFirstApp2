using System;
using System.Collections.Generic;
using FinalTask.Models;

namespace FinalTask.Games
{
    public class DiceGame : CasinoGameBase
    {
        private readonly int diceCount;

        private readonly int minValue;

        private readonly int maxValue;

        private List<Dice> playerDice;

        private List<Dice> computerDice;

        public DiceGame(int diceCount, int minValue, int maxValue)
        {
            if (diceCount < 1)
            {
                throw new ArgumentException("Dice count must be at least 1.", nameof(diceCount));
            }

            if (minValue < 1 || maxValue < minValue)
            {
                throw new ArgumentException("Invalid min/max values.");
            }

            this.diceCount = diceCount;
            this.minValue = minValue;
            this.maxValue = maxValue;
        }

        protected override void FactoryMethod()
        {
            this.playerDice = new List<Dice>();
            this.computerDice = new List<Dice>();
        }

        public override void PlayGame()
        {
            this.CreateDice();

            int playerScore = this.CalculateScore(this.playerDice);
            int computerScore = this.CalculateScore(this.computerDice);

            this.PrintResults(playerScore, computerScore);
            this.ResolveResult(playerScore, computerScore);
        }

        private void CreateDice()
        {
            for (int i = 0; i < this.diceCount; i++)
            {
                this.playerDice.Add(new Dice(this.minValue, this.maxValue));
                this.computerDice.Add(new Dice(this.minValue, this.maxValue));
            }
        }

        private int CalculateScore(List<Dice> dice)
        {
            int total = 0;

            foreach (var die in dice)
            {
                total += die.Number;
            }

            return total;
        }

        private void PrintResults(int playerScore, int computerScore)
        {
            Console.WriteLine($"Your total: {playerScore}");
            Console.WriteLine($"Computer total: {computerScore}");
        }

        private void ResolveResult(int playerScore, int computerScore)
        {
            if (playerScore > computerScore)
            {
                Console.WriteLine("You win!");
                this.OnWinInvoke();
            }
            else if (playerScore < computerScore)
            {
                Console.WriteLine("You lose!");
                this.OnLooseInvoke();
            }
            else
            {
                Console.WriteLine("Draw!");
                this.OnDrawInvoke();
            }
        }
    }
}