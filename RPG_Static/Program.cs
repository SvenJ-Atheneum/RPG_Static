namespace RPG_Static
{
    internal class Program
    {
        static void Main()
        {
            Character c1 = new Warrior("Aragorn", 100, 20, 5);
            Character c2 = new Mage("Gandalf", 80, 25, 50);
            Character c3 = new Warrior("Boromir", 90, 18, 4);

            Console.WriteLine("Totaal aantal characters:");
            Console.WriteLine(Character.GetTotalCharacters());
        }
    }
}
