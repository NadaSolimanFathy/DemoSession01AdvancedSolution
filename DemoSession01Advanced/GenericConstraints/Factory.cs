namespace DemoSession01Advanced.GenericConstraints
{
    internal class Factory<T> where T : class, new()
    {

        public T Create()
        {
            return new T();
        }
    }
}
