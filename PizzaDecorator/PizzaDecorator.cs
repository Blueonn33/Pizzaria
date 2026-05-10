using Pizzaria.PizzaDecorator.Interfaces;

namespace Pizzaria.PizzaDecorator
{
    public class PizzaDecorator : IPizza
    {
        protected IPizza pizza;

        public PizzaDecorator(IPizza pizza)
        {
            this.pizza = pizza;
        }

        public virtual List<string> GetIngredients()
        {
            return pizza.GetIngredients();
        }

        public virtual string GetName()
        {
            return pizza.GetName();
        }
    }
}
