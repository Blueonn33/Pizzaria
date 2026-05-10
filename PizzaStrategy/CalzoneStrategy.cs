using Pizzaria.PizzaBuilder;
using Pizzaria.PizzaStrategy.Interfaces;

namespace Pizzaria.PizzaStrategy
{
    public class CalzoneStrategy : IPizzaStrategy
    {
        public Pizza BuildPizza()
        {
            return new PizzaBuilder.PizzaBuilder()
                .SetName("Калцоне")
                .AddDough("Пълнозърнесто")
                .AddSauce("Доматен")
                .AddIngredients("Шунка, Гъби, Кашкавал")
                .Build();
        }
    }
}
