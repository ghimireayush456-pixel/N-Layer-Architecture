using System; 
using System.Collections.Generic; 
using System.Windows.Forms; 
public class PizzaModel
{
    public string Size { get; set; }
    public string CrustColor { get; set; }
    public List<string> Ingredients { get; set; } = new List<string>();
    public List<string> ExtraToppings { get; set; } = new List<string>();
}