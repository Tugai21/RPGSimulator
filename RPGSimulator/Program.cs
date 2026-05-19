using RPGSimulator.Builder;
using RPGSimulator.Command;
using RPGSimulator.Decorator;
using RPGSimulator.Decorator.RpgSimulator.Decorator;
using RPGSimulator.Facade;

internal class Program
{
    static void Main(string[] args)
    {
        HeroDirector director = new HeroDirector();
        InventoryManager inventory = new InventoryManager();
        BattleManager battleManager = new BattleManager();

        try
        {
            HeroBuilder warriorBuilder = new WarriorBuilder();
            director.Construct(warriorBuilder, "Артъс");
            Hero warrior = warriorBuilder.GetHero();

            HeroBuilder mageBuilder = new MageBuilder();
            director.Construct(mageBuilder, "Гандалф");
            Hero mage = mageBuilder.GetHero();

            Console.WriteLine("--- Статистики на Героите ---");
            warrior.ShowStats();
            mage.ShowStats();
            Console.WriteLine();

            Weapon sword = new BaseSword();
            Weapon poisonSword = new PoisonEnchantment(new BaseSword());
            Weapon staff = new BaseStaff();
            Weapon fireStaff = new FireEnchantment(new BaseStaff());

            inventory.AddToInventory(warrior, sword);
            inventory.AddToInventory(warrior, poisonSword);
            inventory.AddToInventory(warrior, staff);
            inventory.AddToInventory(mage, poisonSword);
            inventory.AddToInventory(mage, fireStaff);

            Console.WriteLine("--- Екипиране ---");
            inventory.TryEquipWeapon(warrior, sword); 
            inventory.TryEquipWeapon(warrior, staff);
            inventory.TryEquipWeapon(warrior, poisonSword);
            inventory.TryEquipWeapon(mage, poisonSword);
            inventory.TryEquipWeapon(mage, fireStaff);
            inventory.TryEquipWeapon(mage, staff);
            Console.WriteLine();
            Console.WriteLine("--- Начало на Битката ---");

            GameCommand attack1 = new AttackCommand(warrior, mage);
            battleManager.ExecuteCommand(attack1);

            GameCommand attack2 = new AttackCommand(mage, warrior);
            battleManager.ExecuteCommand(attack2);
            Console.WriteLine();

            Console.WriteLine("--- Използване на Undo ---");
            battleManager.UndoLastTurn(); 
            battleManager.UndoLastTurn(); 
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Грешка: {ex.Message}");
        }
    }
}