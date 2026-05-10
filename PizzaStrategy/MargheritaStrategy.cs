using Pizzaria.PizzaBuilder;
using Pizzaria.PizzaStrategy.Interfaces;

namespace Pizzaria.PizzaStrategy
{
    public class MargheritaStrategy : IPizzaStrategy
    {
        public Pizza BuildPizza()
        {
            return new PizzaBuilder.PizzaBuilder()
                .SetName("Маргарита")
                .AddDough("Бяло")
                .AddSauce("Доматен")
                .AddIngredients("Пармезан, Моцарела, Чесън")
                .Build();
        }
    }
}
