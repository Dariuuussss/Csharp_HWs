using System;

public class GameTimer
{
    private int seconds;
    public event Action? TimeUp;
    public GameTimer(int seconds)
    {
        this.seconds = seconds;
    }
    public void Tick()
    {
        if (seconds <= 0)
        {
            return;
        }
        seconds--;
        if (seconds == 0)
        {
            TimeUp?.Invoke();
        }
    }
}
internal class Program
{
    static void Main()
    {
        GameTimer timer = new GameTimer(3);
        timer.TimeUp += ShowMessage;
        timer.Tick();
        timer.Tick();
        timer.Tick();
    }

    static void ShowMessage()
    {
        Console.WriteLine("Время вышло!");
    }
}
