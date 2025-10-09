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

        // Standard rules
        if ((player == "Rock" && computer == "Scissors") ||
            (player == "Paper" && computer == "Rock") ||
            (player == "Scissors" && computer == "Paper"))
            return "You Win!";

// Custom options for button6 and button7
// Use user-provided custom choices for button6 and button7
private string _customChoice1;
    private string _customChoice2;

    public void SetCustomChoices(string custom1, string custom2)
    {
        _customChoice1 = custom1;
        _customChoice2 = custom2;
    }

    private string GetResult(string player, string computer)
    {
        //
        if (player == computer)
            return "Draw";

        // Standard rules
        if ((player == "Rock" && computer == "Scissors") ||
            (player == "Paper" && computer == "Rock") ||
            (player == "Scissors" && computer == "Paper"))
            return "You Win!";

        // Custom options for button6 and button7 using user input
        if (!string.IsNullOrEmpty(_customChoice1) && !string.IsNullOrEmpty(_customChoice2))
        {
            if ((player == "Rock" && (computer == "Scissors" || computer == _customChoice1)) ||
                (player == "Paper" && (computer == "Rock" || computer == _customChoice2)) ||
                (player == "Scissors" && (computer == "Paper" || computer == _customChoice1)) ||
                (player == _customChoice1 && (computer == _customChoice2 || computer == "Paper")) ||
                (player == _customChoice2 && (computer == "Scissors" || computer == "Rock")))
                return "You Win!";
        }

        return "You Lose!";
    }

        return "You Lose!";
    }

    public string GetScore()
    {
        return $"Player: {PlayerScore} / {MaxScore} - Computer: {ComputerScore} / {MaxScore}";
    }
}
