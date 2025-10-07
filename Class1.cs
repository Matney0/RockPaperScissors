using System;

public class Class1
{
    private static readonly string[] Choices = { "Rock", "Paper", "Scissors" };
    private Random _random = new Random();

    public string PlayerChoice { get; private set; }
    public string ComputerChoice { get; private set; }
    public string Result { get; private set; }
    public int PlayerScore { get; private set; }
    public int ComputerScore { get; private set; }
    public int MaxScore { get; } = 5;

    public void ChooseRock()
    {
        Play("Rock");
    }

    public void ChoosePaper()
    {
        Play("Paper");
    }

    public void ChooseScissors()
    {
        Play("Scissors");
    }

    private void Play(string playerChoice)
    {
        if (PlayerScore >= MaxScore || ComputerScore >= MaxScore)
            return;

        PlayerChoice = playerChoice;
        ComputerChoice = Choices[_random.Next(Choices.Length)];
        Result = GetResult(PlayerChoice, ComputerChoice);

        if (Result == "You Win!")
            PlayerScore++;
        else if (Result == "You Lose!")
            ComputerScore++;
    }

    private string GetResult(string player, string computer)
    {
        if (player == computer)
            return "Draw";
        if ((player == "Rock" && computer == "Scissors") ||
            (player == "Paper" && computer == "Rock") ||
            (player == "Scissors" && computer == "Paper"))
            return "You Win!";
        return "You Lose!";
    }

    public string GetScore()
    {
        return $"Player: {PlayerScore} / {MaxScore} - Computer: {ComputerScore} / {MaxScore}";
    }
}
