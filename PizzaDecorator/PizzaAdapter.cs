using Pizzaria.PizzaBuilder;
using Pizzaria.PizzaDecorator.Interfaces;

namespace Pizzaria.PizzaDecorator
{
    public class PizzaAdapter : IPizza
    {
        private Pizza pizza;

        public PizzaAdapter(Pizza pizza)
        {
            this.pizza = pizza;
        }

        public List<string> GetIngredients()
        {
            return pizza.Ingredients;
        }

        public string GetName()
        {
            return pizza.Name;
        }
    }
}
