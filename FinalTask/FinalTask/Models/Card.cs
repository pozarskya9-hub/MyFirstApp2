namespace FinalTask.Models
{
    public readonly struct Card
    {
        public Suit Suit { get; }

        public Rank Rank { get; }

        public Card(Suit suit, Rank rank)
        {
            this.Suit = suit;
            this.Rank = rank;
        }

        public override string ToString()
        {
            return $"{this.Rank} of {this.Suit}";
        }
    }
}