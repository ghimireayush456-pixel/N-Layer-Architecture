using System.Collections.Generic;
using System.IO;
using System;

public class PizzaDAO
{
    private List<PizzaModel> pizzaOrder = new List<PizzaModel>();

    public int AddPizza(PizzaModel pizza)
    {
        pizzaOrder.Add(pizza);
        return pizzaOrder.Count;
    }

    public List<PizzaModel> GetOrder() => pizzaOrder;

    public bool SaveOrderToFile()
    {
        string dir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "App_Data");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);
        string filePath = Path.Combine(dir, "PizzaOrder.txt");

        try
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                foreach (var pizza in pizzaOrder)
                {
                    string details = $"Size: {pizza.Size}, Crust: {pizza.CrustColor}, Ingredients: {string.Join(", ", pizza.Ingredients)}, Add-Ons: {string.Join(", ", pizza.ExtraToppings)}";
                    writer.WriteLine(details);
                }
            }
            return true;
        }
        catch { return false; }
    }
}