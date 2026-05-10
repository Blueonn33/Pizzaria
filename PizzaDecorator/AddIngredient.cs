using Pizzaria.PizzaDecorator.Interfaces;

namespace Pizzaria.PizzaDecorator
{
    public class AddIngredient : PizzaDecorator
    {
        public AddIngredient(IPizza pizza) : base(pizza) { }

        public override List<string> GetIngredients()
        {
            Console.Write("Въведи съставка: ");
            string ingredient = Console.ReadLine();

            var list = base.GetIngredients().ToList();

            if (list.Contains(ingredient))
            {
                Console.WriteLine("Пицата вече съдържа съставката\n");
            }
            else
            {
                Console.WriteLine("\nПицата е готова:");
                list.Add(ingredient);
            }

            return list;
        }
    }
}
