using System;

class Program
{
    static void Main()
    {
        List<Order> orders = new List<Order>();
        //List<Product> products = new List<Product>();
        //List<Address> addresses = new List<Address>();
        //List<Customer> customers = new List<Customer>();

        Address address1 = new Address("123 Road Name", "Placingtion", "Idaho", "USA");

        Customer customer1 = new Customer("Jhon B.", address1);

        Product product1 = new Product("Toaster", "1234", 13.51, 3);
        Product product2 = new Product("Bat", "567", 5.50, 1);
        Product product3 = new Product("Foot", "928136", 10041.20, 2);

        Order order1 = new Order(customer1);
        order1.addProduct(product1);
        order1.addProduct(product2);
        order1.addProduct(product3);
        orders.Add(order1);
        


        Address address2 = new Address("777 Food Place", "Iwantsleep", "Stark", "Ireland");

        Customer customer2 = new Customer("Adam Apple", address2);

        Product product4 = new Product("Pineapple", "287", 5.54, 2);
        Product product5 = new Product("Ribbon", "76153", 3.33, 2);
        Product product6 = new Product("Car", "98136", 30000.30, 1);

        Order order2 = new Order(customer2);
        order2.addProduct(product4);
        order2.addProduct(product5);
        order2.addProduct(product6);
        orders.Add(order2);

        foreach (Order o in orders)
        {
            Console.WriteLine($"{o.packageLabel()}\n {o.shippingLabel()}\n Total cost: {o.totalCost()}$\n");
        }
    }
}