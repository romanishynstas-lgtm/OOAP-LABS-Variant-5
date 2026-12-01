using System;
using System.Collections.Generic;



// ===== НЕЗМІННИЙ КЛАС АДРЕСИ =====
// Поля задаються лише в конструкторі і більше не змінюються.
// "Зміна" адреси створює НОВИЙ об'єкт, а старий лишається як був.
sealed class Address
{
    public string City { get; }
    public string Street { get; }
    public string House { get; }

    public Address(string city, string street, string house)
    {
        City = city;
        Street = street;
        House = house;
    }

    // методи "зміни" повертають нову адресу
    public Address WithCity(string city) { return new Address(city, Street, House); }
    public Address WithStreet(string street, string house) { return new Address(City, street, house); }

    public override string ToString()
    {
        return "м. " + City + ", вул. " + Street + ", буд. " + House;
    }
}

class Person
{
    public string Name;
    public string Phone;
    public Address CurrentAddress { get; private set; }
    private List<Address> history = new List<Address>(); // старі адреси

    public Person(string name, string phone, Address address)
    {
        Name = name;
        Phone = phone;
        CurrentAddress = address;
    }

    // нова адреса: старий об'єкт іде в історію, ставимо новий
    public void SetAddress(Address newAddress)
    {
        history.Add(CurrentAddress);
        CurrentAddress = newAddress;
    }

    public void Print()
    {
        Console.WriteLine(Name + ", тел. " + Phone + ", " + CurrentAddress);
        foreach (Address a in history)
            Console.WriteLine("   попередня адреса: " + a);
    }
}

class NoteBook
{
    private List<Person> people = new List<Person>();

    public void Add(Person p) { people.Add(p); }
    public Person Find(string name) { return people.Find(p => p.Name == name); }

    public void PrintAll()
    {
        foreach (Person p in people)
            p.Print();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        NoteBook book = new NoteBook();

        // одна адреса спільна для двох людей - це безпечно, бо змінити її ніхто не може
        Address family = new Address("Київ", "Хрещатик", "22");

        book.Add(new Person("Іван Петренко", "0501112233", new Address("Львів", "Городоцька", "45")));
        book.Add(new Person("Олена Коваленко", "0672223344", family));
        book.Add(new Person("Микола Коваленко", "0672229999", family));

        Console.WriteLine("Усі записи:");
        book.PrintAll();

        // Олена переїжджає: створюється НОВИЙ об'єкт адреси
        Person olena = book.Find("Олена Коваленко");
        olena.SetAddress(olena.CurrentAddress.WithCity("Харків"));

        Console.WriteLine("\nОлена переїхала до Харкова.");
        Console.WriteLine("Спільний об'єкт адреси не змінився: " + family);

        Console.WriteLine("\nПісля переїзду:");
        book.PrintAll();   // у Миколи адреса лишилась київська

        Console.ReadKey();
    }
}