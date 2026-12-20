abstract class Enemy
{
    public string Name { get; protected set; }
    private int _health = 100;
    public int Health
    {
        get {  return _health; }
        protected set
        {
            if (value > 100) _health = 100;
            else if (value < 0) _health = 0;
            else _health = value;
        }
    }

    public Enemy(string name, int health) 
    {
        Name = name;
        Health = health; 
    }

    public abstract void Attack();

    public virtual void TakeDamage(int damage) { Health -= damage; }
}

class Goblin : Enemy
{
    public int Gold { get; private set; } = 0;

    public Goblin(string name) : base(name, 50) { }

    public void Steal(int amount)
    {
        if (amount > 0)
            Gold += amount;
    }

    public void Heal(int amount)
    {
        if (amount > 0)
            Health += amount;
    }

    public override void Attack()
    {
        Console.WriteLine($"{Name} тычет ножом");
    }
}

class Troll : Enemy
{
    public Troll(string name) : base(name, 100) { }

    public override void TakeDamage(int damage) { base.TakeDamage(damage / 2); }

    public override void Attack()
    {
        Console.WriteLine($"{Name} бьет дубиной");
    }
}
