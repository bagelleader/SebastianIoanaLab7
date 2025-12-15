using SQLite;
using SebastianIoanaLab7.Models;

namespace SebastianIoanaLab7.Data
{
    public class ShoppingListDatabase
    {
        readonly SQLiteAsyncConnection _database;

        public ShoppingListDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);

            // tabelele din Lab 8 + Lab 9
            _database.CreateTableAsync<ShopList>().Wait();
            _database.CreateTableAsync<Product>().Wait();
            _database.CreateTableAsync<ListProduct>().Wait();
            _database.CreateTableAsync<Shop>().Wait();

        }

        public Task<List<Shop>> GetShopsAsync()
        {
            return _database.Table<Shop>().ToListAsync();
        }

        public Task<int> SaveShopAsync(Shop shop)
        {
            if (shop.ID != 0)
                return _database.UpdateAsync(shop);
            else
                return _database.InsertAsync(shop);
        }

        // ---------------- ShopList ----------------
        public Task<List<ShopList>> GetShopListsAsync()
            => _database.Table<ShopList>().ToListAsync();

        public Task<int> SaveShopListAsync(ShopList slist)
        {
            if (slist.ID != 0)
                return _database.UpdateAsync(slist);

            return _database.InsertAsync(slist);
        }

        public Task<int> DeleteShopListAsync(ShopList slist)
            => _database.DeleteAsync(slist);

        // ---------------- Product ----------------
        public Task<List<Product>> GetProductsAsync()
            => _database.Table<Product>().ToListAsync();

        public Task<int> SaveProductAsync(Product product)
        {
            if (product.ID != 0)
                return _database.UpdateAsync(product);

            return _database.InsertAsync(product);
        }

        public Task<int> DeleteProductAsync(Product product)
            => _database.DeleteAsync(product);

        // ---------------- ListProduct ----------------
        public Task<int> SaveListProductAsync(ListProduct listProduct)
        {
            if (listProduct.ID != 0)
                return _database.UpdateAsync(listProduct);

            return _database.InsertAsync(listProduct);
        }

        // toate legăturile (ListProduct) pentru o listă dată
        public Task<List<ListProduct>> GetListProductsAsync(int shopListID)
        {
            return _database.Table<ListProduct>()
                            .Where(lp => lp.ShopListID == shopListID)
                            .ToListAsync();
        }

        // legătura specifică dintre o listă și un produs (folosită la Delete Item)
        public Task<ListProduct?> GetListProductByIDsAsync(int shopListID, int productID)
        {
            return _database.Table<ListProduct>()
                            .Where(lp => lp.ShopListID == shopListID && lp.ProductID == productID)
                            .FirstOrDefaultAsync();
        }

        // șterge o înregistrare din tabelul de legătură
        public Task<int> DeleteListProductAsync(ListProduct listProduct)
        {
            return _database.DeleteAsync(listProduct);
        }
    }
}
