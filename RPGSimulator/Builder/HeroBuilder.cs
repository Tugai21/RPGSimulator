namespace RPGSimulator.Builder
{
    public abstract class HeroBuilder
    {
        protected Hero hero = new Hero();
        public Hero GetHero() { return hero; }

        public abstract void SetName(string name);
        public abstract void BuildStats();
    }
}