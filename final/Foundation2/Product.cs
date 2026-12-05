using System.ComponentModel.Design.Serialization;

class Product
{
    private string _name;
    private string _ID;
    private double _price;
    private int _amount;
    private double cost;
    public Product(string name, string ID, double price, int amount)
    {
        _name = name;
        _ID = ID;
        _price = price;
        _amount = amount;
    }
    public double getCost()
    {
        cost = _price * _amount;
        return cost;

    }
    public string getName()
    {
        return _name;
    }
    public string getID()
    {
        return _ID;
    }
    public string getInfo()
    {
        return $"Product: {_name} \nID: {_ID} \nPrice per unit: {_price} \nQuanity: {_amount}";
    }
}