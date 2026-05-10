namespace Pizzaria.PizzaBuilder
{
    public class Pizza
    {
        public string Name
        {
            get; set;
        }

        public List<string> Ingredients { get; set; } = new List<string>();

        public void Show()
        {
            Console.WriteLine($"Пица: {Name}");
            Console.WriteLine($"Съставки: {string.Join(", ", Ingredients)}");
        }
    }
}
