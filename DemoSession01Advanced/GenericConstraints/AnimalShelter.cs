namespace DemoSession01Advanced.GenericConstraints
{
    internal class AnimalShelter<T> where T : Animal
    {


        private List<T> animals = new List<T>();
        public void Add(T animal)
        {
            animals.Add(animal);
        }
        public void MakeAllSpeak()
        {
            foreach (T item in animals)
            {
                Console.WriteLine(item.Speak());
            }
        }

    }
}
