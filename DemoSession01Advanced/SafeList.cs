namespace DemoSession01Advanced
{
    internal class SafeList<T>
    {

        private List<T> items = new List<T>();
        public void Add(T item)
        {
            items.Add(item);
        }

        public T GetAT(int index)
        {
            if (index>= 0 && index< items.Count)
                return items[index];


            return default;

        }

    }
}
