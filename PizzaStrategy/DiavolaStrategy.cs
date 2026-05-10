using Pizzaria.PizzaBuilder;
using Pizzaria.PizzaStrategy.Interfaces;

namespace Pizzaria.PizzaStrategy
{
    public class DiavolaStrategy : IPizzaStrategy
    {
        public Pizza BuildPizza()
        {
            return new PizzaBuilder.PizzaBuilder()
                .SetName("Диавола")
                .AddDough("Бяло")
                .AddSauce("Доматен")
                .AddIngredients("Шунка, Люти чушки, Топено сирене, Луканка")
                .Build();
        }
    }
}
