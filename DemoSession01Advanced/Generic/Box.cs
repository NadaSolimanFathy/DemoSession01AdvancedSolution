namespace DemoSession01Advanced.Generic
{
    internal class Box<T>
    {
        public T Value { get; set; }

        public Box(T value)
        {
            Value=value;
        }
    }

}
