public class ShoppingCart : IShoppingCart
{
    public Dictionary<IProduct, int> products = new Dictionary<IProduct, int>();

    public void AddProduct(IProduct product, int quantity)
    {
        if (products.ContainsKey(product))
        {
            products[product] += quantity;
        }
        else
        {
            products.Add(product, quantity);
        }
    }

    public void RemoveProduct(IProduct product, int quantity)
    {
        if (products.ContainsKey(product))
        {
            products[product] -= quantity;
            if (products[product] <= 0)
            {
                products.Remove(product);
            }
        }
    }

    public int Checkout()
    {
        int totalPrice = products.Sum(p => p.Key.Price * p.Value);
        return totalPrice;
    }

    public List<(string category, int total)> ProductCategoryWithPrice()
    {
        var categoryTotals = products.GroupBy(p => p.Key.Category).Select(g => (category: g.Key, total: g.Sum(p => p.Key.Price * p.Value))).ToList();
        return categoryTotals;
    }

    public List<(string productName, int quantity, int unitPrice)> ProductWithCount()
    {
        return products.Select(p => (productName: p.Key.Name, quantity: p.Value, unitPrice: p.Key.Price)).ToList();
    }


}