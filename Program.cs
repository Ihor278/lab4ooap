using System;
using System.Text;

// Інтерфейс Phone
interface IPhone
{
    void MakeCall(string number);
}

// Звичайний телефон
class MobilePhone : IPhone
{
    public void MakeCall(string number)
    {
        Console.WriteLine($"Здійснюємо звичайний дзвінок на номер {number}");
    }
}

// Клас VideoCamera для відеодзвінків
class VideoCamera
{
    public void StartVideo()
    {
        Console.WriteLine("Відео камера увімкнена");
    }

    public void StopVideo()
    {
        Console.WriteLine("Відео камера вимкнена");
    }
}

// ADAPTER:VideoCamera до інтерфейсу IPhone
class VideoCallAdapter : IPhone
{
    private VideoCamera _videoCamera;

    public VideoCallAdapter(VideoCamera videoCamera)
    {
        _videoCamera = videoCamera;
    }

    public void MakeCall(string number)
    {
        _videoCamera.StartVideo();
        Console.WriteLine($"Здійснюємо відеодзвінок на номер {number}");
        _videoCamera.StopVideo();
    }
}

// Клас SKYPE
class Skype
{
    private IPhone _phone;

    public Skype(IPhone phone)
    {
        _phone = phone;
    }

    public void Call(string number)
    {
        _phone.MakeCall(number);
    }
}

// Консольне меню
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== SKYPE Simulator ===");
            Console.WriteLine("1. Звичайний дзвінок");
            Console.WriteLine("2. Відеодзвінок");
            Console.WriteLine("0. Вийти");
            Console.Write("Оберіть опцію: ");

            string choice = Console.ReadLine();

            if (choice == "0")
                break;

            Console.Write("Введіть номер телефону: ");
            string number = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    IPhone mobile = new MobilePhone();
                    Skype skypeCall = new Skype(mobile);
                    skypeCall.Call(number);
                    break;

                case "2":
                    VideoCamera camera = new VideoCamera();
                    IPhone videoAdapter = new VideoCallAdapter(camera); // використання ADAPTER
                    Skype skypeVideoCall = new Skype(videoAdapter);
                    skypeVideoCall.Call(number);
                    break;

                default:
                    Console.WriteLine("Невірний вибір!");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
            Console.ReadKey();
        }
    }
}