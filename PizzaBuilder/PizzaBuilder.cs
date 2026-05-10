namespace Pizzaria.PizzaBuilder
{
    public class PizzaBuilder
    {
        private Pizza pizza = new Pizza();

        public PizzaBuilder SetName(string name)
        {
            pizza.Name = name;
            return this;
        }

        public PizzaBuilder AddDough(string dough)
        {
            pizza.Ingredients.Add(dough + " тесто");
            return this;
        }

        public PizzaBuilder AddSauce(string sause)
        {
            pizza.Ingredients.Add(sause + " сос");
            return this;
        }

        public PizzaBuilder AddIngredients(string ingredients)
        {
            pizza.Ingredients.AddRange(ingredients.Split(", "));
            return this;
        }

        public Pizza Build()
        {
            return pizza;
        }
    }
}
