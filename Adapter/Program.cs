
using System;

// Інтерфейс, який очікує нова система
interface IAudioPlayer
{
    void Play(string file);
}

// Старий клас із несумісним інтерфейсом
class LegacyPlayer
{
    public void PlayFile(string path)
    {
        Console.WriteLine("Відтворення аудіофайлу: " + path);
    }
}

// Адаптер для сумісності старого класу з новою системою
class PlayerAdapter : IAudioPlayer
{
    private LegacyPlayer player;

    public PlayerAdapter(LegacyPlayer player)
    {
        this.player = player;
    }

    public void Play(string file)
    {
        player.PlayFile(file);
    }
}

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("АДАПТЕР");

        LegacyPlayer oldPlayer = new LegacyPlayer();

        IAudioPlayer player = new PlayerAdapter(oldPlayer);

        Console.Write("Введіть назву аудіофайлу: ");
        string file = Console.ReadLine();

        player.Play(file);
    }
}
