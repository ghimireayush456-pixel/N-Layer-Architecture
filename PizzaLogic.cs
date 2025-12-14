using System; 
using System.Collections.Generic;
using System.Windows.Forms; 
public class PizzaLogic
{
    private PizzaDAO dao = new PizzaDAO();

    public (bool isValid, int count) AddPizza(PizzaModel pizza)
    {
        // Here, add validation if needed
        int total = dao.AddPizza(pizza);
        return (true, total);
    }

    public List<PizzaModel> GetOrder() => dao.GetOrder();

    public bool SaveOrder() => dao.SaveOrderToFile();
}