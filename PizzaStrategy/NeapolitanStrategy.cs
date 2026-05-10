using Pizzaria.PizzaBuilder;
using Pizzaria.PizzaStrategy.Interfaces;

namespace Pizzaria.PizzaStrategy
{
    public class NeapolitanStrategy : IPizzaStrategy
    {
        public Pizza BuildPizza()
        {
            return new PizzaBuilder.PizzaBuilder()
                .SetName("Неаполитана")
                .AddDough("Бяло")
                .AddSauce("Доматен")
                .AddIngredients("Босилек, Моцарела, Маслини")
                .Build();
        }
    }
}
