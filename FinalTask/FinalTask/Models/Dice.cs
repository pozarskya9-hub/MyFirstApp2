using System;
using FinalTask.Exceptions;

namespace FinalTask.Models
{
    public readonly struct Dice
    {
        private readonly int min;
        private readonly int max;
        private readonly Random random;

        public int Number => this.random.Next(this.min, this.max + 1);

        public Dice(int min, int max)
        {
            if (min < 1 || min > int.MaxValue || max < 1 || max > int.MaxValue || min > max)
            {
                throw new WrongDiceNumberException(min, 1, int.MaxValue);
            }

            this.min = min;
            this.max = max;
            this.random = new Random();
        }
    }
}