namespace DemoSession01Advanced.GenericConstraints
{
    internal class Cat : Animal, ICloneable
    {
        public Cat() : base("")
        {

        }
        public Cat(string name) : base(name)
        {
        }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        public override string Speak()
        {
            return "Meow";
        }
    }
}
