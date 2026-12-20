namespace DemoSession01Advanced.Generic
{
    internal class MyStack<T>
    {
        private T[] items;//NULL
        public MyStack(int capacity)//5
        {
            items=new T[capacity];
        }
        private int top;// 0 //push 100 --> 1 , push 200 -->2
        public int Count => top;

        #region Methods

        //Push : Add New Item At Top
        public void Push(T item)
        {
            if (top < items.Length)
                items[top++]=item;

        }
        //Pop : Remove Last Item And Return IT

        public T Pop()
        {
            if (top>0)
                return items[--top];

            return default;
        }
        //Peek :  Return Last  Item

        public T Peek()
        {
            if (top>0)
                return items[top -1];

            return default;
        }


        #endregion
    }
}
