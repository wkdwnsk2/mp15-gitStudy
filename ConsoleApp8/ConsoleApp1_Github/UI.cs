namespace ConsoleApp1_Github;

public class UI
{
    private Monster _target;

    public UI(Monster monster)
    {
        _target = monster;
        monster.Health.Subscribe(RefreshUI);
        
    }

    public void RefreshUI(int value)
    {
        Console.WriteLine($"UI 갱신");
    }
}