namespace Base
{
    class Company
    {
        string title;
        public Company(string name) => this.title = name;
        public void Print() => System.Console.WriteLine($"Имя: {title}");
    }
}