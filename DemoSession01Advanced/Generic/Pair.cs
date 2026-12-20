namespace DemoSession01Advanced.Generic
{
    internal class Pair<T1, T2>//pair<int>
    {
        public Pair(T1 first, T2 second)
        {
            First=first;
            Second=second;
        }

        //Pair<int,string> --> int First ,,,, string Second
        //Pair<string,int> --> string First ,,,, int Second
        //Pair<int,int> --> int First ,,,, int Second
        //Pair<string,string> --> string First ,,,, string Second
        public T1 First { get; set; }
        public T2 Second { get; set; }
    }
}
