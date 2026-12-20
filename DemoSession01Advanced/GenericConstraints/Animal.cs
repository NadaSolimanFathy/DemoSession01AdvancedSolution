namespace DemoSession01Advanced.GenericConstraints
{
    internal abstract class Animal
    {
        public string Name { get; set; }

        protected Animal(string name)
        {
            Name=name;
        }

        public abstract string Speak();
    }
}
