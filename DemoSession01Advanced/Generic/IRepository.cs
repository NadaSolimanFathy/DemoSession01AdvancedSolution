namespace DemoSession01Advanced.Generic
{
    internal interface IRepository<TEntity, TKey>
    {
        void Add(TEntity item);
        TEntity? GetById(TKey id);
        List<TEntity> GetAll();
        void Delete(TKey id);
    }


    class ProducttRepository : IRepository<Product, int>
    {
        private readonly List<Product> _products = new List<Product>();
        public void Add(Product item)
        {
            _products.Add(item);
        }

        public void Delete(int id)
        {
            Product product = _products.Find(p => p.Id ==id);
            _products.Remove(product);

        }

        public List<Product> GetAll()
        {
            return _products;
        }

        public Product? GetById(int id)
        {
            return _products.Find(p => p.Id ==id);
        }
    }
}
