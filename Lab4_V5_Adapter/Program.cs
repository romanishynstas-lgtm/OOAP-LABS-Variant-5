using System;

// ===== ЦІЛЬОВИЙ ІНТЕРФЕЙС (Target) =====
// Skype вміє працювати тільки з цим інтерфейсом
interface IPhone
{
    void MakeCall(string contact);
}

// Звичайний голосовий дзвінок - уже підходить під інтерфейс
class AudioPhone : IPhone
{
    public void MakeCall(string contact)
    {
        Console.WriteLine("Вмикаємо мікрофон...");
        Console.WriteLine("Голосовий дзвінок до " + contact + " розпочато.");
    }
}

// ===== КЛАС, ЯКИЙ АДАПТУЄМО (Adaptee) =====
// Відеокамера має свої методи і НЕ реалізує IPhone.
// Вважаємо, що змінити цей клас ми не можемо (наприклад, це чужа бібліотека)
class VideoCamera
{
    public void TurnOn()
    {
        Console.WriteLine("Камеру увімкнено.");
    }

    public void StartStream(string receiver)
    {
        Console.WriteLine("Відеопотік передається до " + receiver + ".");
    }

    public void TurnOff()
    {
        Console.WriteLine("Камеру вимкнено.");
    }
}

// ===== АДАПТЕР (Adapter) =====
// Реалізує потрібний інтерфейс IPhone, а всередині використовує VideoCamera
class VideoCallAdapter : IPhone
{
    private VideoCamera camera; // об'єкт, який адаптуємо

    public VideoCallAdapter(VideoCamera camera)
    {
        this.camera = camera;
    }

    // виклик MakeCall перетворюється на виклики методів камери
    public void MakeCall(string contact)
    {
        Console.WriteLine("Вмикаємо мікрофон...");
        camera.TurnOn();
        camera.StartStream(contact);
        Console.WriteLine("Відеодзвінок до " + contact + " розпочато.");
    }

    public void EndCall()
    {
        camera.TurnOff();
    }
}

// ===== КЛІЄНТ =====
// Skype знає тільки про IPhone і не знає про існування VideoCamera
class Skype
{
    public void Call(IPhone phone, string contact)
    {
        Console.WriteLine("\n[Skype] Виклик абонента " + contact + "...");
        phone.MakeCall(contact);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Skype skype = new Skype();
        IPhone audio = new AudioPhone();
        VideoCallAdapter video = new VideoCallAdapter(new VideoCamera());

        // звичайний голосовий дзвінок - адаптер не потрібен
        skype.Call(audio, "Олена");

        // відеодзвінок - камера працює через адаптер
        skype.Call(video, "Андрій");
        video.EndCall();

        Console.ReadKey();
    }
}