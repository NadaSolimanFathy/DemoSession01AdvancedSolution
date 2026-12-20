namespace DemoSession01Advanced.GenericConstraints
{
    internal class Dog : Animal
    {
        public Dog(string name) : base(name)
        {
        }

        public override string Speak()
        {
            return "Woof";
        }
    }
}
