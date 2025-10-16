    class Person
{
    string name;
    Company company;
    public Person(string name, Company company)
    {
        this.name = name;
        this.company = company;
    }

    public void Print()
    {
        System.Console.WriteLine($"Имя: {name}");
        company.Print();
    }
}


