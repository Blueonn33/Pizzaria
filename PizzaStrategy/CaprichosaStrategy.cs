using Pizzaria.PizzaBuilder;
using Pizzaria.PizzaStrategy.Interfaces;

namespace Pizzaria.PizzaStrategy
{
    public class CaprichosaStrategy : IPizzaStrategy
    {
        public Pizza BuildPizza()
        {
            return new PizzaBuilder.PizzaBuilder()
                .SetName("Капричоза")
                .AddDough("Бяло")
                .AddIngredients("Колбас, Моцарела, Пеперони")
                .Build();
        }
    }
}
