using System;
using System.Collections.Generic;
using System.IO;



class Student
{
    public string Name;
    public string BirthDate;
    public string Faculty;
    public string Group;
    public bool Budget; // true - державне замовлення, false - контракт

    public Student(string name, string birthDate, string faculty, string group, bool budget)
    {
        Name = name;
        BirthDate = birthDate;
        Faculty = faculty;
        Group = group;
        Budget = budget;
    }

    public string Info()
    {
        string form = Budget ? "державне замовлення" : "за кошти фізичних осіб";
        return Name + ", д.н. " + BirthDate + ", " + Faculty + ", гр. " + Group + ", " + form;
    }
}

class Room
{
    public int Number;
    public string Type;
    public int Places;
    public double BudgetRent;
    public double ContractRent;
    public List<Student> Students = new List<Student>();

    public Room(int number, int places)
    {
        Number = number;
        Places = places;
        if (places == 3) { Type = "трьохмісна"; BudgetRent = 700; ContractRent = 1000; }
        else { Type = "двомісна"; BudgetRent = 900; ContractRent = 1200; }
    }

    public string Report()
    {
        string text = "Кімната №" + Number + "\nТип: " + Type + "\nМешканців: " + Students.Count + " з " + Places + "\n";
        foreach (Student s in Students)
            text += "  - " + s.Info() + "; квартплата: " + (s.Budget ? BudgetRent : ContractRent) + " грн\n";
        return text;
    }
}

// ===== SINGLETON: гуртожиток існує в єдиному екземплярі =====
class Dormitory
{
    // єдиний екземпляр, створюється одразу (рання ініціалізація)
    private static readonly Dormitory instance = new Dormitory();

    private List<Room> rooms = new List<Room>();

    // приватний конструктор: через new ззовні створити гуртожиток неможливо
    private Dormitory() { }

    // єдина точка доступу
    public static Dormitory Instance
    {
        get { return instance; }
    }

    public void AddRoom(int number, int places) { rooms.Add(new Room(number, places)); }

    public void AddStudent(int roomNumber, Student s)
    {
        Room room = rooms.Find(r => r.Number == roomNumber);
        if (room != null && room.Students.Count < room.Places)
            room.Students.Add(s);
        else
            Console.WriteLine("Не вдалося заселити " + s.Name + " у кімнату " + roomNumber);
    }

    public void SaveReport(string fileName)
    {
        string text = "ЗВІТ ПО ГУРТОЖИТКУ\n\n";
        foreach (Room r in rooms)
            text += r.Report() + "\n";

        File.WriteAllText(fileName, text);
        Console.WriteLine(text);
        Console.WriteLine("Звіт збережено у файл " + fileName);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // кімнати додаємо через Instance
        Dormitory.Instance.AddRoom(101, 2);
        Dormitory.Instance.AddRoom(102, 3);

        // заселяємо студентів - знову через Instance, це той самий гуртожиток
        Dormitory.Instance.AddStudent(101, new Student("Петренко Іван Олегович", "12.03.2005", "ФІОТ", "ІП-21", true));
        Dormitory.Instance.AddStudent(101, new Student("Коваль Андрій Петрович", "05.07.2005", "ФІОТ", "ІП-21", false));
        Dormitory.Instance.AddStudent(102, new Student("Шевчук Максим Ігорович", "21.11.2004", "ФІОТ", "ІП-22", true));
        Dormitory.Instance.AddStudent(102, new Student("Мельник Олег Васильович", "30.01.2005", "ФЕЛ", "ДЕ-22", true));
        Dormitory.Instance.AddStudent(102, new Student("Бондар Ярослав Миколайович", "14.09.2004", "ФЕЛ", "ДЕ-22", false));

        // перевірка: обидві змінні вказують на один і той самий об'єкт
        Dormitory a = Dormitory.Instance;
        Dormitory b = Dormitory.Instance;
        Console.WriteLine("a і b - один і той самий об'єкт: " + ReferenceEquals(a, b) + "\n");

        Dormitory.Instance.SaveReport("report2.txt");

        Console.ReadKey();
    }
}