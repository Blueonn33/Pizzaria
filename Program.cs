using Pizzaria.PizzaDecorator;
using Pizzaria.PizzaDecorator.Interfaces;
using Pizzaria.PizzaStrategy;
using Pizzaria.PizzaStrategy.Interfaces;

namespace Pizzaria
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Пици");
            Console.WriteLine("1. Калцоне");
            Console.WriteLine("2. Капричоза");
            Console.WriteLine("3. Диавола");
            Console.WriteLine("4. Маргарита");
            Console.WriteLine("5. Неаполитана");

            Console.Write("\nВъведи номер: ");
            int choice = int.Parse(Console.ReadLine());
            IPizzaStrategy strategy = null;

            switch (choice)
            {
                case 1:
                    strategy = new CalzoneStrategy();
                    break;
                case 2:
                    strategy = new CaprichosaStrategy();
                    break;
                case 3:
                    strategy = new DiavolaStrategy();
                    break;
                case 4:
                    strategy = new MargheritaStrategy();
                    break;
                case 5:
                    strategy = new NeapolitanStrategy();
                    break;
                default:
                    Console.WriteLine("Невалиден номер");
                    break;
            }

            PizzaBuilder.Pizza basePizza = strategy.BuildPizza();
            IPizza pizza = new PizzaAdapter(basePizza);

            Console.WriteLine(pizza.GetName());
            Console.WriteLine("Съставки: " + string.Join(", ", pizza.GetIngredients()));

            Console.WriteLine("\nДобавки?");
            Console.WriteLine("1. Добавяне на продукт");
            Console.WriteLine("2. Премахване на продукт");
            Console.WriteLine("0. Не пипай пицата");

            Console.Write("\nВъведи номер: ");
            int ingredients = int.Parse(Console.ReadLine());

            switch (ingredients)
            {
                case 0:
                    Console.WriteLine("\nПицата е готова:");
                    break;
                case 1:
                    pizza = new AddIngredient(pizza);
                    break;
                case 2:
                    pizza = new RemoveIngredient(pizza);
                    break;
                default:
                    Console.WriteLine("Невалиден номер");
                    break;
            }

            Console.WriteLine("Съставки: " + string.Join(", ", pizza.GetIngredients()));
        }
    }
}
