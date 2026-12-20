namespace DemoSession01Advanced.Generic
{
    internal class Employee : ICloneable, IEquatable<Employee>
    {
        public int Id { get; set; }

        public object Clone()
        {
            throw new NotImplementedException();
        }

        public bool Equals(Employee? other)
        {
            throw new NotImplementedException();
        }
    }
}
