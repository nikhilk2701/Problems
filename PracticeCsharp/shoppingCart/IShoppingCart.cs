public interface IShoppingCart
{
    void AddProduct(IProduct product, int quantity);
    void RemoveProduct(IProduct product, int quantity);
    int Checkout();
    List<(string category, int total)> ProductCategoryWithPrice();
    List<(string productName, int quantity, int unitPrice)> ProductWithCount();
}