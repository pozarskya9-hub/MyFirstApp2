using System;

namespace FinalTask.Exceptions
{
    public class WrongDiceNumberException : Exception
    {
        public WrongDiceNumberException(int number, int min, int max)
            : base($"Invalid dice number: {number}. Allowed range is {min} to {max}.")
        {
        }
    }
}