using System;
using System.Collections.Generic;
using System.IO;


// ===== МЕШКАНЕЦЬ: теж клонується через ICloneable =====
class Student : ICloneable
{
    public string Name;
    public string BirthDate;
    public string Faculty;
    public string Group;
    public bool Budget; // true - державне замовлення, false - за кошти фізичних осіб

    public Student(string name, string birthDate, string faculty, string group, bool budget)
    {
        Name = name;
        BirthDate = birthDate;
        Faculty = faculty;
        Group = group;
        Budget = budget;
    }

    public object Clone()
    {
        return MemberwiseClone();
    }

    public string Info()
    {
        string form = Budget ? "державне замовлення" : "за кошти фізичних осіб";
        return Name + ", д.н. " + BirthDate + ", " + Faculty + ", гр. " + Group + ", " + form;
    }
}


abstract class Room : ICloneable
{
    public int Number;
    public string Type;
    public int Places;
    public double BudgetRent;   // квартплата для державників
    public double ContractRent; // квартплата для контрактників
    public List<Student> Students = new List<Student>();

    // головний метод шаблону Prototype (з інтерфейсу ICloneable)
    public object Clone()
    {
        // 1) MemberwiseClone - вбудована ПОВЕРХНЕВА копія (номер, тип, тарифи)
        Room copy = (Room)MemberwiseClone();

        // 2) робимо копію ГЛИБОКОЮ: новий список і копія кожного студента
        copy.Students = new List<Student>();
        foreach (Student s in Students)
            copy.Students.Add((Student)s.Clone());

        return copy;
    }

    public bool AddStudent(Student s)
    {
        if (Students.Count >= Places)
        {
            Console.WriteLine("Кімната " + Number + " заповнена! " + s.Name + " не заселено.");
            return false;
        }
        Students.Add(s);
        return true;
    }

    public double GetRent(Student s)
    {
        return s.Budget ? BudgetRent : ContractRent;
    }

    public string Report()
    {
        string text = "Кімната №" + Number + "\n";
        text += "Тип: " + Type + "\n";
        text += "Мешканців: " + Students.Count + " з " + Places + "\n";
        foreach (Student s in Students)
            text += "  - " + s.Info() + "; квартплата: " + GetRent(s) + " грн\n";
        return text;
    }
}

// ===== КОНКРЕТНІ ПРОТОТИПИ =====
class DoubleRoom : Room
{
    public DoubleRoom()
    {
        Type = "двомісна";
        Places = 2;
        BudgetRent = 900;
        ContractRent = 1200;
    }
}

class TripleRoom : Room
{
    public TripleRoom()
    {
        Type = "трьохмісна";
        Places = 3;
        BudgetRent = 700;
        ContractRent = 1000;
    }
}


class Dormitory
{
    private List<Room> rooms = new List<Room>();

    public void AddRoom(Room r) { rooms.Add(r); }

   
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

        // прототипи (зразки) кімнат
        Room doubleProto = new DoubleRoom();
        Room tripleProto = new TripleRoom();

        // нові кімнати створюємо клонуванням зразків
        Room r101 = (Room)doubleProto.Clone();
        r101.Number = 101;

        Room r102 = (Room)tripleProto.Clone();
        r102.Number = 102;

        // заселяємо студентів
        r101.AddStudent(new Student("Петренко Іван Олегович", "12.03.2005", "ФІОТ", "ІП-21", true));
        r101.AddStudent(new Student("Коваль Андрій Петрович", "05.07.2005", "ФІОТ", "ІП-21", false));

        r102.AddStudent(new Student("Шевчук Максим Ігорович", "21.11.2004", "ФІОТ", "ІП-22", true));
        r102.AddStudent(new Student("Мельник Олег Васильович", "30.01.2005", "ФЕЛ", "ДЕ-22", true));
        r102.AddStudent(new Student("Бондар Ярослав Миколайович", "14.09.2004", "ФЕЛ", "ДЕ-22", false));

        // кімната 103 - повна копія заповненої кімнати 101 (глибока копія)
        Room r103 = (Room)r101.Clone();
        r103.Number = 103;
        r103.Students[0].Name = "Лисенко Дмитро Андрійович";

        // перевірка глибокої копії: зміна в копії не зачепила оригінал
        Console.WriteLine("У кімнаті 101 перший мешканець: " + r101.Students[0].Name);
        Console.WriteLine("У кімнаті 103 перший мешканець: " + r103.Students[0].Name + "\n");

        Dormitory dorm = new Dormitory();
        dorm.AddRoom(r101);
        dorm.AddRoom(r102);
        dorm.AddRoom(r103);

        dorm.SaveReport("report.txt");

        Console.ReadKey();
    }
}