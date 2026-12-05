class Customer
{
    private string _name;
    private Address _address;
    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }
    public bool liveInUSA()
    {
       return _address.inUSA();
    }
    public string getName()//void? because no return
    {
        return$"name: {_name}";
    }

    public string getAddress()
    {
        return _address.fullAddress();
    }
}