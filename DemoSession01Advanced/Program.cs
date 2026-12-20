//using System.ComponentModel;

using DemoSession01Advanced.Generic;
using DemoSession01Advanced.GenericConstraints;

namespace DemoSession01Advanced
{
    internal class Program
    {

        //static void Print(object value)
        //{
        //    //
        //    Console.WriteLine(value++);
        //}


        static void Main(string[] args)
        {
            #region Generic Class
            #region With One Generic Type
            //Console.WriteLine("Hello, World!");
            //Print(10);
            //Print<string>("");
            ////List<Employee> employees

            //Box<int> intBox = new Box<int>(10);
            //Box<string> strBox = new Box<string>("nada");
            //Box<Employee> empBox = new Box<Employee>(new Employee());


            //MyStack<int> numbers = new MyStack<int>(5);
            //MyStack<Employee> emps = new MyStack<Employee>(5);
            //emps.Push(new Employee());
            ////0
            ////0
            ////0
            ////0
            ////0
            //Console.WriteLine(numbers.Count);

            //numbers.Push(10);
            //numbers.Push(20);
            //numbers.Push(30);
            ////numbers.Push("");
            //Console.WriteLine(numbers.Count);
            //Console.WriteLine(numbers.Peek());
            //numbers.Pop();
            //Console.WriteLine(numbers.Peek());  
            #endregion

            #region Multi Type

            //Pair<int, int> intPair = new Pair<int, int>(10, 20);
            //Pair<string, string> stringPair = new Pair<string, string>("", "");
            //Pair<int, string> mixedPair = new Pair<int, string>(0, "");


            //Triple<int, int, int> intTriple = new Triple<int, int, int>();
            //Triple<string, int, int> Triple = new Triple<string, int, int>();

            #endregion

            #endregion

            #region Generic Methods


            //Utility<int>.Swap()

            //Utility utility = new Utility();
            //utility.Value=20;

            //int a = 10;
            //int b = 20;

            //Console.WriteLine(a);
            //Console.WriteLine(b);
            //Utility.Swap(ref a, ref b);
            //Console.WriteLine("-----------------------------");
            //Console.WriteLine(a);
            //Console.WriteLine(b);


            //int[] numbers = { 1, 2, 3, 4, 5, 6 };
            //Utility.PrintArray/*<int>*/(numbers);


            //string[] names = { "ahmed", "mohamed", "omar" };
            //Utility.PrintArray<string>(names);

            #endregion

            #region Generic Interface
            //Product p01 = new Product(1, "TShirt", 200);
            //Product p02 = new Product(2, "Pants", 400);
            //Product p03 = new Product(3, "Suit", 700);

            //ProducttRepository rep = new ProducttRepository();

            //rep.Add(p01);
            //rep.Add(p02);
            //rep.Add(p03);


            //List<Product> all = rep.GetAll();
            //Product product02 = rep.GetById(2);

            //Console.WriteLine(product02); 
            #endregion
            #region Generic Constraints

            // name                                 number
            //1)Primary Constraints                  0-1   class (Specific Class), struct(BI ,UD) , unmaged , notnull
            //2)Secondary Constraints {Interface}    0-M
            //3)Constructor Constraints              0-1


            //Print<Product>(new Product(1, "test prod", 400));
            //Print<Test>(new Test());


            //Container<int> container = new Container<int>(5);
            //Container<string> container = new Container<string>("");



            //AnimalShelter<Cat> shelter = new AnimalShelter<Cat>();
            //shelter.Add(new Cat("Kitty"));

            Cat cat01 = new Cat("Kitty");
            Cat cat02 = new Cat("Kitty");
            int[] numbers = { 1, 2, 3, 6, 7, 8, 9, 4, 20 };
            Cat[] cats = { cat01, cat02 };

            int res = Utility.FindMax(numbers);
            //Cat res = Utility.FindMax<Cat>(cats);

            //Console.WriteLine(res);




            //bool result = cat01 > cat02;


            //Product[] products = { new Product(1, "p01", 200), new Product(2, "p02", 500) };
            //Console.WriteLine(Utility.FindMax(products));

            //Factory<Cat> factory = new Factory<Cat>();
            //Cat cat = factory.Create();


            SafeList<int> list = new SafeList<int>();
            list.Add(10);//0 
            list.Add(20); //1

            Console.WriteLine(list.GetAT(0));
            Console.WriteLine(list.GetAT(100));

            #endregion

        }
        static void Print<T>(T value)
        {
            Console.WriteLine(value);

            //value.Clone();
        }
    }
    struct Test
    {

        public int Age { get; set; }
        public string MyProperty { get; set; }
    }



    //interface IPrinter<T>
    //{


    //    void Print(T employee);
    //}
    //class EmployeePrinter : IPrinter<Employee>
    //{
    //    public void Print(Employee employee)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}

    //class ProductPrinter : IPrinter<Product>
    //{
    //    public void Print(Product employee)
    //    {
    //        throw new NotImplementedException();
    //    }
    //}
}
