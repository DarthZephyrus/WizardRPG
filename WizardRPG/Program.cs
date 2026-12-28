using System;

namespace Ep_7_Project
{
    class Wizard
    {
        public string name;
        public string favoriteSpell;
        public int spellSlots;
        public float experience;
        public float HP;
        public int potion;
        public double age;
        public int level;

        public static int Count;

        public Wizard(string _name, string _favoriteSpell, double _age)
        {
            name = _name;
            favoriteSpell = _favoriteSpell;
            age = _age;
            spellSlots = 3;
            experience = 0;
            

            Count++;
        }
        public void AskGender()
        {
            Console.WriteLine("Are you a male or female?");

            string Gender = Console.ReadLine();

            if(Gender == "male")
            {
                 Console.WriteLine(name + " is a wizard by the age of " + age + ". his favorite spell is " + favoriteSpell);
            }
            else if(Gender == "female")
            {
                 Console.WriteLine(name + " is a witch by the age of " + age + ". her favorite spell is " + favoriteSpell);
            }
            else
            {
                Console.WriteLine("Thats not a gender");
            }
        }
        public void drinkPotion()
        {
            while (Console.ReadKey(true).Key != ConsoleKey.S) {

                }

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(name + " drank a potion. " + name +  " gained 10 HP!");
            Console.ForegroundColor = ConsoleColor.White;
            
            for (int i = 0; i < 10; i++)
            {
                HP++;
            }

            if(potion < 1)
            {
                Console.WriteLine("Ran out of potions");
            }
        }


        public void CastsSpell()
        {
            if (spellSlots > 0)
            {
                while (Console.ReadKey(true).Key != ConsoleKey.Z) {

            }
               Console.ForegroundColor = ConsoleColor.Red;
               Console.WriteLine(name + " casts " + favoriteSpell);
               Console.ForegroundColor = ConsoleColor.White;
            spellSlots--;  
            experience ++;
            HP--; 
            }
            else
            {
                Console.WriteLine(name + " is out of spell slots");
            }
            
        }
        public void Meditate()
        {
            while (Console.ReadKey(true).Key != ConsoleKey.E) {

            }
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine(name + " meditates to regain spell slots");
            spellSlots = 3;
            Console.ForegroundColor = ConsoleColor.White;
        }
        public void LevelUp()
        {
            if(experience == 3)
            {
                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("Congratulations! Your Wizard has leveled up");
                Console.ForegroundColor = ConsoleColor.White;
                level++;
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Random numberGen = new Random();
            
            Console.WriteLine("Press Z To Cast A Spell");
            Console.WriteLine("Press E To Meditate");
            Console.WriteLine("Press S To Drink A Potion");
            

            Console.WriteLine("------------------");
            Console.WriteLine("NOTE :- YOU CAN ONLY USE THESE WHEN YOU NEED THEM");
            Console.WriteLine("------------------");
            Console.WriteLine("What is your wizards/witch name?");
            Console.WriteLine("What is your favourite spell?");
            Console.WriteLine("What is your age?");

            Wizard wizard01 = new Wizard(Console.ReadLine() , Console.ReadLine() , Convert.ToDouble(Console.ReadLine()));
            wizard01.HP = 20f;
            wizard01.experience = 0f;
            wizard01.potion = 2;
            wizard01.level = 0;
            wizard01.AskGender();

            Console.WriteLine("----------------");

            while(wizard01.spellSlots != 0)
            {
                
               Console.ReadKey(true);
               wizard01.CastsSpell();
               
               Console.WriteLine("Spell Slots: " + wizard01.spellSlots);
               Console.WriteLine("Experience: " + wizard01.experience);
               Console.WriteLine("Potions: " + wizard01.potion);
               Console.WriteLine("HP: " + wizard01.HP);
               Console.WriteLine("Level: " + wizard01.level);
            }
            if(wizard01.experience == 3)
            {
               wizard01.LevelUp();
            }
            if(wizard01.spellSlots < 1)
            {
                Console.WriteLine("Your down to 0 spell slots, press E to meditate");
            wizard01.Meditate();
            }
            
            while(wizard01.spellSlots != 0)
            {
                
               Console.ReadKey(true);
               wizard01.CastsSpell();
               
               Console.WriteLine("Spell Slots: " + wizard01.spellSlots);
               Console.WriteLine("Experience: " + wizard01.experience);
               Console.WriteLine("Potions: " + wizard01.potion);
               Console.WriteLine("HP: " + wizard01.HP);
               Console.WriteLine("Level: " + wizard01.level);
            }
            if(wizard01.experience == 6)
            {
                wizard01.LevelUp();
            }
            Console.WriteLine("Oh no, your HP is low! press S to drink a potion"); 
                  
            wizard01.drinkPotion();
                  for (int i = 0; i < 10; i++)
                {
                     wizard01.HP++;
                             
                }
            
            Console.WriteLine("HP: " + wizard01.HP);
            Console.WriteLine("--------------------");
            Console.WriteLine("------------------");
            Console.WriteLine("Number of Players: " + Wizard.Count);
            Console.WriteLine("------------------");
            Console.WriteLine("Thank you for playing!");

            // wait before close
            Console.ReadKey();
        }
    }
}