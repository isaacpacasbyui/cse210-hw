using System;
using System.Collections.Generic;

public class Order
{
    private readonly Customer _customer;
    private readonly List<Product> _products = new List<Product>();

    public Order(Customer customer)
    {
        _customer = customer;
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public decimal GetTotalCost()
    {
        decimal productTotal = 0m;

        foreach (Product product in _products)
        {
            productTotal += product.GetTotalCost();
        }

        decimal shippingCost = _customer.LivesInUSA() ? 5m : 35m;
        return productTotal + shippingCost;
    }

    public string GetPackingLabel()
    {
        List<string> lines = new List<string>();

        foreach (Product product in _products)
        {
            lines.Add($"{product.GetName()} ({product.GetProductId()})");
        }

        return string.Join(Environment.NewLine, lines);
    }

    public string GetShippingLabel()
    {
        return string.Join(Environment.NewLine, _customer.GetName(), _customer.GetFormattedAddress());
    }
}
