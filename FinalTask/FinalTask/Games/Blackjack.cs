using System;
using System.Collections.Generic;
using System.Linq;
using FinalTask.Models;

namespace FinalTask.Games
{
    public class Blackjack : CasinoGameBase
    {
        private const int WinningScore = 21;

        private readonly int cardCount;

        private Queue<Card> deck;

        private List<Card> playerCards;

        private List<Card> computerCards;

        public Blackjack(int cardCount)
        {
            if (cardCount < 2)
            {
                throw new ArgumentException("Card count must be at least 2.", nameof(cardCount));
            }

            this.cardCount = cardCount;
        }
        protected override void FactoryMethod()
        {
            this.playerCards = new List<Card>();
            this.computerCards = new List<Card>();
            this.deck = new Queue<Card>();

            var fullDeck = new List<Card>();

            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    fullDeck.Add(new Card(suit, rank));
                }
            }

            this.Shuffle(fullDeck);
        }

        private void Shuffle(List<Card> cards)
        {
            var random = new Random();
            var shuffled = cards.OrderBy(card => random.Next()).ToList();

            foreach (var card in shuffled)
            {
                this.deck.Enqueue(card);
            }
        }
        public override void PlayGame()
        {
            this.playerCards.Add(this.deck.Dequeue());
            this.playerCards.Add(this.deck.Dequeue());
            this.computerCards.Add(this.deck.Dequeue());
            this.computerCards.Add(this.deck.Dequeue());

            this.PrintHands();

            while (true)
            {
                int playerScore = this.CalculateScore(this.playerCards);
                int computerScore = this.CalculateScore(this.computerCards);

                if (playerScore == computerScore && playerScore < WinningScore)
                {
                    this.playerCards.Add(this.deck.Dequeue());
                    this.computerCards.Add(this.deck.Dequeue());
                    this.PrintHands();
                    continue;
                }

                this.ResolveResult(playerScore, computerScore);
                break;
            }
        }

        private void ResolveResult(int playerScore, int computerScore)
        {
            bool playerBusted = playerScore > WinningScore;
            bool computerBusted = computerScore > WinningScore;

            if (playerScore >= WinningScore && (computerBusted || computerScore < playerScore))
            {
                Console.WriteLine("You win!");
                this.OnWinInvoke();
            }
            else if (computerScore >= WinningScore && (playerBusted || playerScore < computerScore))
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

        private int CalculateScore(List<Card> cards)
        {
            int score = 0;

            foreach (var card in cards)
            {
                score += this.GetCardValue(card.Rank);
            }

            return score;
        }

        private int GetCardValue(Rank rank)
        {
            switch (rank)
            {
                case Rank.Jack:
                case Rank.Queen:
                case Rank.King:
                    return 10;
                case Rank.Ace:
                    return 11;
                default:
                    return (int)rank + 6;
            }
        }

        private void PrintHands()
        {
            Console.WriteLine("Your cards: " + string.Join(", ", this.playerCards));
            Console.WriteLine("Computer cards: " + string.Join(", ", this.computerCards));
        }
    }
}