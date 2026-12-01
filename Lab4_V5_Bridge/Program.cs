using System;



// Відеокамера з умови завдання
class VideoCamera
{
    private string name;

    public VideoCamera(string name) { this.name = name; }

    public void TurnOn() { Console.WriteLine("  Камера \"" + name + "\" увімкнена, йде відео."); }
}

// ===== ІНТЕРФЕЙС РЕАЛІЗАЦІЇ (Implementor): пристрій =====
interface IDevice
{
    string Name { get; }
    void StartMicrophone();
    void StartCamera();
}

// ===== КОНКРЕТНІ РЕАЛІЗАЦІЇ =====
// кожен пристрій має свою відеокамеру
class Laptop : IDevice
{
    private VideoCamera camera = new VideoCamera("веб-камера ноутбука");

    public string Name { get { return "Ноутбук"; } }
    public void StartMicrophone() { Console.WriteLine("  Вбудований мікрофон ноутбука увімкнено."); }
    public void StartCamera() { camera.TurnOn(); }
}

class Smartphone : IDevice
{
    private VideoCamera camera = new VideoCamera("фронтальна камера смартфона");

    public string Name { get { return "Смартфон"; } }
    public void StartMicrophone() { Console.WriteLine("  Мікрофон смартфона увімкнено."); }
    public void StartCamera() { camera.TurnOn(); }
}

// ===== АБСТРАКЦІЯ: дзвінок =====
// Містить посилання на пристрій - це і є "міст"
abstract class Call
{
    protected IDevice device;

    public Call(IDevice device) { this.device = device; }

    public abstract void MakeCall(string contact);
}

// ===== УТОЧНЕНІ АБСТРАКЦІЇ =====
class AudioCall : Call
{
    public AudioCall(IDevice device) : base(device) { }

    public override void MakeCall(string contact)
    {
        Console.WriteLine("[Skype] Голосовий дзвінок до " + contact + " (" + device.Name + ")");
        device.StartMicrophone();
    }
}

class VideoCall : Call
{
    public VideoCall(IDevice device) : base(device) { }

    public override void MakeCall(string contact)
    {
        Console.WriteLine("[Skype] Відеодзвінок до " + contact + " (" + device.Name + ")");
        device.StartMicrophone();
        device.StartCamera();
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        IDevice laptop = new Laptop();
        IDevice phone = new Smartphone();

        // будь-який тип дзвінка працює з будь-яким пристроєм
        new AudioCall(laptop).MakeCall("Олена");
        new VideoCall(laptop).MakeCall("Андрій");
        new AudioCall(phone).MakeCall("Іван");
        new VideoCall(phone).MakeCall("Марія");

        Console.ReadKey();
    }
}