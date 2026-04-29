using System.Diagnostics;
using System.Numerics;
using System.Runtime.Serialization.Formatters;
namespace test14
{
    internal class Program
    {
        static void Main()
        {
            Console.Clear();
            Console.CursorVisible = false;
            List<string> options = new List<string>(){"Start","Exit"};
            Menu startMenu = new Menu("Game", options,75,0);
            if (startMenu.OptionsObject() == 1) {return;}
            
            Random rand = new Random();
            List<Fighter> fighters = new List<Fighter>
            {
                new Knight("Link", 250,50,20),
                new Knight("Christophe", 150,100,30),
                new Knight("Tank", 500,40,40),
                new Barbarian("Devil", 80,500,0),
                new Barbarian("Australopithecus",300,150,10),
                new Barbarian("Hunter",130,150,20),
                new Cleric("Soraka", 300,10,20),
                new Cleric("Dude", 210,20,30),
                new Cleric("Doctor", 450,15,10)     
            };
            List<Fighter> firstTeam = new List<Fighter>();
            Menu choiceCharacter = new Menu("Choice character",fighters
            .Select(f => $"{f.Class} | {f.Name} | HP: {f.Health}/{f.MaxHealth} | DMG: {f.Damage} | ARM: {f.Armor}")
            .ToList(),0,0);
            while (firstTeam.Count < 3)
            {   
                Console.Clear();
                
                int fighterNumber = choiceCharacter.OptionsObject();
                
                firstTeam.Add(fighters[fighterNumber].Clone());  
            }
            Menu menu = new Menu("Options", new List<string> {"Fight", "Shop","Surrender"},75,0);
            Menu shop = new Menu("Shop", new List<string> {"Level up - 15 coins", "Restore HP - 10 coins", "Exit"},75,0);
            Menu error = new Menu("Error",new List<string>{"You don't have enough coins!!!"},75,5);
            int i = 0;
            int coins = 0;
            while (firstTeam.Count != 0 )
            {
                Console.Clear();
                Console.SetCursorPosition(100,0);
                Console.WriteLine($"Fight - {i}");
                Console.SetCursorPosition(100,1);
                Console.WriteLine($"Coins - {coins}");


                int actionIndex = menu.OptionsObject();

                switch (actionIndex)
                {
                    case 0:
                        Fight fight = new Fight(firstTeam,fighters,1+i);
                        fight.FightCommands();
                        i++;
                        coins+=10*i;
                    break;
                    case 1:
                        while(true)
                        {
                            Console.Clear();
                            Menu character = new Menu("Your team",firstTeam
                            .Select(f => $"{f.Name} | HP: {f.Health}/{f.MaxHealth} | DMG: {f.Damage} | ARM: {f.Armor}")
                            .ToList(),0,0);
                            character.Object();
                            actionIndex = shop.OptionsObject();
                            if (actionIndex == 0)
                            {
                                if (coins<15)
                                {
                                    error.Object();
                                    Console.ReadLine();
                                }
                                else
                                {
                                    firstTeam[character.OptionsObject()]++;
                                    coins-=15;
                                }
                                
                            }
                            else if (actionIndex == 1)
                            {
                                if (coins<10)
                                {
                                    error.Object();
                                    Console.ReadLine();
                                }
                                else
                                {
                                    firstTeam.HealthRes();
                                    coins-=10;
                                }
                                
                            }
                            else if (actionIndex == 2)
                            {
                                break;

                            }
                            
                        }
                        
                    break;
                    case 2:
                        Console.Clear();
                        return;
                }
            }    
        }
    }
    abstract class Fighter
    {
        private string _name;
        private string _class = "class";
        private int _health;
        private int _maxHealth;
        private int _damage;
        private int _armor;
        private bool _life = true;

        public Fighter(string name, int health, int damage, int armor)
        {
            _name = name;
            _health = health;
            _maxHealth = health;
            _damage = damage;
            _armor = armor;
        }

        public string Name
        {
            get { return _name; } 
        }
        public int Health
        {
            get { return _health; }
            set 
            { 
                if (value <= _maxHealth)
                    _health = value;
                else
                    _health = _maxHealth;      
            }
        } 
        public int MaxHealth
        {
            get { return _maxHealth; }
            set {_maxHealth = value;}
        }
        public int Damage
        {
            get { return _damage; }
            set { _damage = value; }
        }
        public int Armor
        {
            get { return _armor; }
            set 
            { 
                if (value <= 70)
                    _armor = value;
                else
                    _armor = 70; 
            }
        }
        public bool Life
        {
            get { return _life; }
        }

        public virtual string Class
        {
            get{ return _class;}
        }

        public static bool operator true(Fighter x){return x.Life;}
        public static bool operator false(Fighter x){return x.Life;}
        public abstract Fighter Clone();
          
        public void TakeDamage(int damage)
        {
            Health -= damage - (damage * Armor/100);
            if (Health <= 0)
            {
                Health = 0;
                _life = false;
            }
        }

       

        public virtual void Ability(){}
        public abstract void Increment();

        public static Fighter operator ++(Fighter x)
        {
            x.Increment();
            return x;
        }

        

    }

    static class FighterList
    {
        public static List<Fighter> HealthRes(this List<Fighter> fighters)
        {
            foreach (Fighter fighter in fighters)
            {
                fighter.Health = fighter.MaxHealth;
            }
            return fighters;
        }
    }

    class Barbarian : Fighter
    {
        private string _class = "Barbarian";
        public Barbarian(string name,  int health, int damage, int armor):base(name, health, damage, armor){}
        public override string Class
        {
            get{ return _class;}
        }
        public override void Ability()
        {
            Damage += 5;
        }

        public override Fighter Clone()
        {
            return new Barbarian(Name, Health, Damage, Armor);
        }

        public override void Increment()
        {
            MaxHealth += 15;
            Damage += 30;
            Armor += 3;
        }
        
        
    }
    class Knight : Fighter
    {
        private string _class = "Knight";
        public Knight(string name, int health, int damage, int armor):base(name, health, damage, armor){}
        
        public override string Class
        {
            get{ return _class;}
        }
        public override void Ability()
        {
            Armor += 4;
        }
        public override Fighter Clone()
        {
            return new Knight(Name, Health, Damage, Armor);
        }

        public override void Increment()
        {
            MaxHealth+=30;
            Damage += 10;
            Armor += 7;
        }
    }

    class Cleric : Fighter
    {
        private int _restoringHealth = 100;
        private string _class = "Cleric";
        public Cleric(string name, int health, int damage, int armor):base(name, health, damage, armor){}
        public override string Class
        {
            get{ return _class;}
        }
        public override Fighter Clone()
        {
            return new Cleric(Name, Health, Damage, Armor);
        }

        public void Ability(Fighter fighter)
        {
            fighter.Health = fighter.Health + _restoringHealth;
            Console.WriteLine($"{Name} исцеляет {fighter.Name} на {_restoringHealth} HP.");
        } 
        public override void Increment()
        {
            MaxHealth+=50;
            Damage += 10;
            Armor += 3;
            _restoringHealth += 50;
        } 
    }
    class Menu
    {
        private string _zagolovok;
        private List<string> _text;
        private int _x;
        private int _y;

        public Menu(string zagolovok, List<string> text, int x, int y)
        {
            _zagolovok = zagolovok;
            _text = text;
            _x = x;
            _y = y;
        }
        private int MaxLength()
        {
            int max = 0;
            for (int i = 0; i < _text.Count; i++)
            {
               if (_text[i].Length > max)
               {
                max = _text[i].Length;
               } 
            }
            return max;
        }
        private void DrawBorders(int x, int y, int zY)
        {
            for (int i = 0; i <= y + zY; i++)
            {
                Console.SetCursorPosition(_x,_y+i);
                
                    if (i == 0)
                    {
                        Console.WriteLine('╔' + new string('═', x - 1) + '╗'); 
                    }
                    else if (i == zY && zY != 0)
                    {
                       Console.WriteLine('╟' + new string('═', x - 1) + '╣');  
                    }
                    else if (i == y+zY)
                    {
                        Console.WriteLine('╚' + new string('═', x - 1) + '╝');
                    }
                    else
                    {
                        Console.WriteLine('║' + new string(' ', x - 1) + '║');
                    }
                Console.WriteLine();
            }
        }

        public void Object()
        {
            int zY = 2;
            DrawBorders(MaxLength()+5,_text.Count+1,zY);
            Console.SetCursorPosition((MaxLength()+4-_zagolovok.Length)/2 + _x, (zY+1)/2 + _y);
            Console.WriteLine(_zagolovok);
                
            for (int i = 0; i < _text.Count; i++)
            {
                Console.SetCursorPosition(_x+zY,_y+zY+i+1);
                Console.WriteLine($" {_text[i]}");
                
            }
        }
        public int OptionsObject()
        {
            int zY = 2;
            ConsoleKeyInfo pressedKey = new ConsoleKeyInfo();
            int choiceIndex = 0;
            while (pressedKey.Key != ConsoleKey.Enter)
            {
                DrawBorders(MaxLength()+5, _text.Count+1, zY);
                Console.SetCursorPosition((MaxLength()+4-_zagolovok.Length)/2 + _x, (zY+1)/2 + _y);
                Console.WriteLine(_zagolovok);
                
                for (int i = 0; i < _text.Count; i++)
                {
                    Console.SetCursorPosition(_x+zY,_y+zY+1+i);
                    if (i == choiceIndex)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"→ {_text[i]}");
                        Console.ForegroundColor = ConsoleColor.White;
                    }
                    else
                    {
                        Console.WriteLine($" {_text[i]}");
                    }
                }
                
                pressedKey = Console.ReadKey();

                if (pressedKey.Key == ConsoleKey.DownArrow && choiceIndex < _text.Count - 1)
                {
                    choiceIndex++;
                }
                else if (pressedKey.Key == ConsoleKey.UpArrow && choiceIndex > 0)
                {
                    choiceIndex--;
                }
            }
            return choiceIndex;   
        }
        
    }

    class Fight
    {
        private List<Fighter> _fighters;
        private List<Fighter> _firstTeam;
        private List<Fighter> _secondTeam;
        private Random rand = new Random();

        public Fight(List<Fighter> firstTeam, List<Fighter> fighters, int countEnemy)
        {
            _firstTeam = firstTeam;
            _secondTeam = new List<Fighter>{};
            _fighters = fighters;
            for (int i = 0; i < countEnemy; i++)
            {
                _secondTeam.Add(_fighters[rand.Next(0,_fighters.Count)].Clone());
            }
        }

        public void FightCommands()
        {
            while (true)
            {
                Console.Clear();
                Menu character = new Menu("Your team",_firstTeam
                .Select(f => $"{f.Name} | HP: {f.Health}/{f.MaxHealth} | DMG: {f.Damage} | ARM: {f.Armor}")
                .ToList(),0,0);

                Menu enemyVisible = new Menu("Еnemy team",_secondTeam
                .Select(f => $"{f.Name} | HP: {f.Health}/{f.MaxHealth} | DMG: {f.Damage} | ARM: {f.Armor}")
                .ToList(),60,0);

                enemyVisible.Object();
                int fighterIndex = character.OptionsObject();
                Fighter selectedFighter = _firstTeam[fighterIndex];
                
                

                List<string> actions = new List<string> { "Attack", "Ability"};

               
                Menu action = new Menu("Action",actions,40,0);
                int actionIndex = action.OptionsObject();

                if (actionIndex == 0)
                {
                    int enemyIndex = enemyVisible.OptionsObject();
                    Fighter enemy = _secondTeam[enemyIndex];

                    enemy.TakeDamage(selectedFighter.Damage);
                    Console.ReadLine();
                }
                else if (actionIndex == 1)
                {
                    if (selectedFighter is Cleric cleric)
                    { 
                        fighterIndex = character.OptionsObject();

                        cleric.Ability(_firstTeam[fighterIndex]);
                        Console.ReadLine();
                    }
                    else
                    {
                        selectedFighter.Ability();
                        Console.ReadLine();
                    }
                }
                
                Fighter enemyAttack = _secondTeam[rand.Next(_secondTeam.Count)];
                _firstTeam[rand.Next(_firstTeam.Count)].TakeDamage(enemyAttack.Damage);
                
                _firstTeam.RemoveAll(f => !f.Life);
                _secondTeam.RemoveAll(f => !f.Life);
                if (_firstTeam.Count == 0 || _secondTeam.Count == 0)
                {
                    if (_firstTeam.Count == 0)
                    {
                        Console.SetCursorPosition(0,30);
                        Console.WriteLine("YOU'VE LOST!!!");
                    }
                    else if (_secondTeam.Count == 0)
                    {
                        Console.SetCursorPosition(0,30);
                        Console.WriteLine("YOU'VE WON!!!");
                    }
                    break;
                }   
            }        
        }

    }

}

    

