using System;
using System.Collections.Generic;

public static class Program
{
    public static void Main()
    {
        Address usAddress = new Address("125 Maple Lane", "Boise", "Idaho", "USA");
        Customer usCustomer = new Customer("Emily Davis", usAddress);
        Order usOrder = new Order(usCustomer);
        usOrder.AddProduct(new Product("USB Cable", "EL-101", 8.50m, 2));
        usOrder.AddProduct(new Product("Desk Lamp", "EL-205", 24.00m, 1));

        Address internationalAddress = new Address("Av. Amazonas 120", "Quito", "Pichincha", "Ecuador");
        Customer internationalCustomer = new Customer("Daniel Rivera", internationalAddress);
        Order internationalOrder = new Order(internationalCustomer);
        internationalOrder.AddProduct(new Product("Notebook", "ST-110", 4.25m, 3));
        internationalOrder.AddProduct(new Product("Pen Set", "ST-225", 6.50m, 2));
        internationalOrder.AddProduct(new Product("Pencil Case", "ST-408", 9.75m, 1));

        List<Order> orders = new List<Order> { usOrder, internationalOrder };
        int orderNumber = 1;

        foreach (Order order in orders)
        {
            Console.WriteLine($"Order {orderNumber}");
            Console.WriteLine("Packing label");
            Console.WriteLine(order.GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine("Shipping label");
            Console.WriteLine(order.GetShippingLabel());
            Console.WriteLine(FormattableString.Invariant($"Total including shipping: ${order.GetTotalCost():0.00}"));
            Console.WriteLine();

            orderNumber++;
        }
    }
}
