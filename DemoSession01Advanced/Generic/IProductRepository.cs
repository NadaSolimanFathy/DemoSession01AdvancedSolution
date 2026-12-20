namespace DemoSession01Advanced.Generic
{
    internal interface IProductRepository
    {
        void Add(Product product);
        Product? GetById(int id);
        List<Product> GetAll();
        void Delete(int id);

    }
    internal interface IEmployeeRepository
    {
        void Add(Employee emp);
        Employee? GetById(int id);
        List<Employee> GetAll();
        void Delete(int id);

    }

    class ProductRepository : IProductRepository
    {
        public void Add(Product product)
        {
            throw new NotImplementedException();
            //dbContext.Set<T>.Add(T)
            //dbContext.Set<Dept>.Add()
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public List<Product> GetAll()
        {
            throw new NotImplementedException();
        }

        public Product? GetById(int id)
        {
            throw new NotImplementedException();
        }
    }
    class Customer { }

    interface ICustomerRepository
    {
        void Add(Customer customer);
        Customer? GetById(int id);
    }
}
