using Pizzaria.PizzaDecorator.Interfaces;

namespace Pizzaria.PizzaDecorator
{
    public class RemoveIngredient : PizzaDecorator
    {
        public RemoveIngredient(IPizza pizza) : base(pizza) { }

        public override List<string> GetIngredients()
        {
            var list = base.GetIngredients().ToList();

            Console.Write("Въведи съставка: ");
            string ingredient = Console.ReadLine();

            if (!list.Contains(ingredient))
            {
                Console.WriteLine("Пицата не съдържа съставката\n");
            }
            else
            {
                Console.WriteLine("\nПицата е готова:");
                list.Remove(ingredient);
            }

            return list;
        }
    }
}
