using System;

public class Monster
{
    public string Name;
    public int HP;
    public event Action<string>? Died;
    public void TakeDamage(int damege)
    {
        if (HP > 0)
        {
            HP = Math.Max(0, HP - damege);
            if (HP == 0)
            { Died?.Invoke(Name); }
        }
    }
    
}
public class Program
{
    public static void Main()
    {
        Monster goblin = new Monster();
        goblin.Name = "Гоблин";
        goblin.HP = 30;

        goblin.Died += LogDeath;
        goblin.Died += GiveExperience;

        goblin.TakeDamage(15);
        goblin.TakeDamage(20);
    }
    public static void LogDeath(string name)
    {
        Console.WriteLine($"[Лог] Монстр {name} убит");
    }
    public static void GiveExperience(string name) { Console.WriteLine($"[Опыт] +50 за {name}"); }


}
