using System;

#region
enum GameState
{
    Menu,
    Playing,
    Paused,
    GameOver
}

class Game
{
    public GameState State { get; private set; } = GameState.Menu;

    public void StartGame()
    {
        if (State == GameState.GameOver)
        {
            Console.WriteLine("Нельзя начать новую игру — игра завершена");
            return;
        }

        State = GameState.Playing;
        Console.WriteLine("Игра запущена");
    }

    public void PauseGame()
    {
        if (State != GameState.Playing)
        {
            Console.WriteLine("Нельзя поставить на паузу — игра не запущена");
            return;
        }

        State = GameState.Paused;
        Console.WriteLine("Игра на паузе");
    }

    public void ResumeGame()
    {
        if (State != GameState.Paused)
        {
            Console.WriteLine("Нельзя продолжить — игра не на паузе");
            return;
        }

        State = GameState.Playing;
        Console.WriteLine("Игра продолжена");
    }

    public void EndGame()
    {
        State = GameState.GameOver;
        Console.WriteLine("Игра завершена");
    }

    public void ShowState()
    {
        Console.WriteLine("Текущее состояние: " + State);
    }
}

#endregion

#region ===== ACCESS LEVEL =====

enum AccessLevel
{
    Guest,
    User,
    Moderator,
    Admin
}

class Account
{
    public string Name { get; set; }
    public AccessLevel Level { get; set; }

    public Account(string name, AccessLevel level)
    {
        Name = name;
        Level = level;
    }

    public bool CanAccess(string action)
    {
        bool result = false;

        switch (action)
        {
            case "read":
                result = true;
                break;

            case "write":
                result = Level >= AccessLevel.User;
                break;

            case "delete":
                result = Level >= AccessLevel.Moderator;
                break;

            case "full":
                result = Level == AccessLevel.Admin;
                break;
        }

        Console.WriteLine($"{Name} -> {action}: {result}");
        return result;
    }
}

#endregion

#region 

enum PaymentStatus
{
    Pending,
    Completed,
    Failed,
    Refunded
}

class Payment
{
    public int Id { get; set; }
    public double Amount { get; set; }
    public PaymentStatus Status { get; private set; } = PaymentStatus.Pending;

    public Payment(int id, double amount)
    {
        Id = id;
        Amount = amount;
    }

    public void Pay()
    {
        if (Status == PaymentStatus.Completed)
        {
            Console.WriteLine("Ошибка: уже оплачено");
            return;
        }

        Status = PaymentStatus.Completed;
        Console.WriteLine("Оплата выполнена");
    }

    public void Fail()
    {
        Status = PaymentStatus.Failed;
        Console.WriteLine("Платёж не прошёл");
    }

    public void Refund()
    {
        if (Status != PaymentStatus.Completed)
        {
            Console.WriteLine("Нельзя вернуть деньги — платеж не завершён");
            return;
        }

        Status = PaymentStatus.Refunded;
        Console.WriteLine("Деньги возвращены");
    }

    public void Show()
    {
        Console.WriteLine($"Payment #{Id} | {Amount} | {Status}");
    }
}

#endregion

#region ===== MAIN MENU =====

class Program
{
    static void Main()
    {
        Game game = new Game();
        Account acc = new Account("Alex", AccessLevel.Moderator);
        Payment pay = new Payment(1, 100);

        while (true)
        {
            Console.WriteLine("\n===== ENUM MENU =====");
            Console.WriteLine("1 - Game");
            Console.WriteLine("2 - Account");
            Console.WriteLine("3 - Payment");
            Console.WriteLine("0 - Exit");
            Console.Write("Выбор: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    GameMenu(game);
                    break;

                case "2":
                    AccountMenu(acc);
                    break;

                case "3":
                    PaymentMenu(pay);
                    break;

                case "0":
                    return;
            }
        }
    }

    static void GameMenu(Game game)
    {
        Console.WriteLine("\n1-Start 2-Pause 3-Resume 4-End 5-State");
        string c = Console.ReadLine();

        switch (c)
        {
            case "1": game.StartGame(); break;
            case "2": game.PauseGame(); break;
            case "3": game.ResumeGame(); break;
            case "4": game.EndGame(); break;
            case "5": game.ShowState(); break;
        }
    }

    static void AccountMenu(Account acc)
    {
        Console.WriteLine("\nВведите действие (read/write/delete/full): ");
        string act = Console.ReadLine();

        acc.CanAccess(act);
    }

    static void PaymentMenu(Payment pay)
    {
        Console.WriteLine("\n1-Pay 2-Fail 3-Refund 4-Show");
        string c = Console.ReadLine();

        switch (c)
        {
            case "1": pay.Pay(); break;
            case "2": pay.Fail(); break;
            case "3": pay.Refund(); break;
            case "4": pay.Show(); break;
        }
    }
}

#endregion
