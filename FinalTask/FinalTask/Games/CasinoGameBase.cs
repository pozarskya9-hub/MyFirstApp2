using System;

namespace FinalTask.Games
{
    public abstract class CasinoGameBase
    {
        public event Action OnWin;

        public event Action OnLoose;

        public event Action OnDraw;

        protected CasinoGameBase()
        {
            this.FactoryMethod();
        }

        public abstract void PlayGame();

        protected abstract void FactoryMethod();

        protected void OnWinInvoke()
        {
            this.OnWin?.Invoke();
        }

        protected void OnLooseInvoke()
        {
            this.OnLoose?.Invoke();
        }

        protected void OnDrawInvoke()
        {
            this.OnDraw?.Invoke();
        }
    }
}