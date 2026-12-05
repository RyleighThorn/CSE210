using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Security;

class Order
{
    private List<Product> _product = new List<Product>();
    private Customer _customer;
    //private int sum;
    public Order(Customer customer)
    {
        _customer = customer;
    }
    public void addProduct(Product product) 
    {
        _product.Add(product);
    }
    public double totalCost()
    {
        double sum = 0;
        foreach(Product item in _product)
        {
            sum+=item.getCost();
        }
            if (_customer.liveInUSA() == true)
            {
                sum+=5;
                return sum;
            }
            else
            {
                sum+=35;
                return sum;
            }
        
    }
    public string packageLabel()
    {
        string label = "Package label:\n";
        foreach(Product item in _product)
        {
            
            label+=$"{item.getName()}\n {item.getID()}\n";
        }
        return label;
    }
    public string shippingLabel()
    {
        return $"{_customer.getAddress()}\n{_customer.getName()}";
    }
}