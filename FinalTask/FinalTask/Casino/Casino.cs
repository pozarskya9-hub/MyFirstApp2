using System;
using FinalTask.Games;
using FinalTask.Services;

namespace FinalTask.Casino
{
    public class Casino : IGame
    {
        private const long MaxBank = 1_000_000;

        private const long StartingBank = 1_000;

        private const string ProfileFileName = "player_profile";

        private readonly ISaveLoadService<PlayerProfile> saveLoadService;

        private PlayerProfile profile;

        public Casino(ISaveLoadService<PlayerProfile> saveLoadService)
        {
            this.saveLoadService = saveLoadService;
        }
        public void StartGame()
        {
            Console.WriteLine("Welcome to the Casino!");

            this.LoadOrCreateProfile();

            CasinoGameBase game = this.ChooseGame();

            if (this.profile.Bank <= 0)
            {
                Console.WriteLine("No money? Kicked!");
                this.SaveProfile();
                return;
            }

            long bet = this.AskForBet();

            this.SubscribeToGameEvents(game, bet);

            game.PlayGame();

            Console.WriteLine("Thanks for playing! Goodbye.");

            this.SaveProfile();
        }
        private void LoadOrCreateProfile()
        {
            var loaded = this.saveLoadService.LoadData(ProfileFileName);

            if (loaded != null)
            {
                this.profile = loaded;
                Console.WriteLine($"Welcome back, {this.profile.Name}!");
                return;
            }

            Console.WriteLine("No profile found. Let's create one.");
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            this.profile = new PlayerProfile
            {
                Name = name,
                Bank = StartingBank
            };
        }
        private CasinoGameBase ChooseGame()
        {
            Console.WriteLine("Choose a game: 1 - Blackjack, 2 - Dice");

            string input = Console.ReadLine();

            if (input == "1")
            {
                Console.WriteLine("You chose Blackjack.");
                return new Blackjack(2);
            }

            Console.WriteLine("You chose Dice.");
            return new DiceGame(2, 1, 6);
        }
        private long AskForBet()
        {
            Console.WriteLine($"Your bank: {this.profile.Bank}");
            Console.Write("Enter your bet: ");

            string input = Console.ReadLine();

            if (!long.TryParse(input, out long bet) || bet <= 0 || bet > this.profile.Bank)
            {
                Console.WriteLine("Invalid bet. Setting bet to 1.");
                return 1;
            }

            return bet;
        }
        private void SubscribeToGameEvents(CasinoGameBase game, long bet)
        {
            game.OnWin += () => this.HandleWin(bet);
            game.OnLoose += () => this.HandleLoose(bet);
            game.OnDraw += this.HandleDraw;
        }

        private void HandleWin(long bet)
        {
            this.profile.Bank += bet;

            if (this.profile.Bank > MaxBank)
            {
                long remainder = this.profile.Bank - MaxBank;
                this.profile.Bank = MaxBank;

                Console.WriteLine($"You broke the casino's bank! A new one will be built. Remaining amount: {remainder}");
            }
        }

        private void HandleLoose(long bet)
        {
            this.profile.Bank -= bet;

            if (this.profile.Bank > MaxBank)
            {
                this.profile.Bank /= 2;
                Console.WriteLine("You wasted half of your bank money in casino's bar");
            }
        }

        private void HandleDraw()
        {
            Console.WriteLine("It's a draw, your bet is returned.");
        }

        private void SaveProfile()
        {
            this.saveLoadService.SaveData(this.profile, ProfileFileName);
        }
    }
}