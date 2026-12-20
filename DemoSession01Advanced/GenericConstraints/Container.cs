namespace DemoSession01Advanced.GenericConstraints
{
    internal class Container<T> where T : struct
    {

        public T Value { get; set; }

        public Container(T value)
        {
            Value=value;
        }
    }
}
