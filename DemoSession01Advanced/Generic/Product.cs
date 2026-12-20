namespace DemoSession01Advanced.Generic
{
    internal class Product : IComparable<Product>
    {
        public Product(int id, string name, decimal price)
        {
            Id=id;
            Name=name;
            Price=price;
        }
        public override string ToString()
        {
            return $"#{Id} , {Name} ,{Price}";
        }

        public int CompareTo(Product? other)
        {
            //this 
            //other
            //this.Price <  other.Price --> -ve
            //this.Price >  other.Price --> +ve
            //this.Price ==  other.Price --> Zero

            //if (other is null ||this.Price > other.Price) return 1;
            //if (this.Price < other.Price) return -1;
            //else return 0;


            if (other is null) return 1;
            else return Price.CompareTo(other.Price);

        }

        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
    }
}
