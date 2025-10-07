namespace RockPaperScissors
{
    public partial class Form1 : Form
    {
        private enum Choice { Rock, Paper, Scissors }

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PlayRound(Choice.Rock);
        }
        //
        private void button2_Click(object sender, EventArgs e)
        {
            PlayRound(Choice.Paper);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            PlayRound(Choice.Scissors);
        }

        // Add these fields to track scores
        private int playerScore = 0;
        private int computerScore = 0;
        private int tieScore = 0;

        private void PlayRound(Choice playerChoice)
        {
            var rnd = new Random();
            Choice computerChoice = (Choice)rnd.Next(0, 3);

            string result;
            if (playerChoice == computerChoice)
            {
                result = "It's a tie!";
                tieScore++;
            }
            else if ((playerChoice == Choice.Rock && computerChoice == Choice.Scissors) ||
                     (playerChoice == Choice.Paper && computerChoice == Choice.Rock) ||
                     (playerChoice == Choice.Scissors && computerChoice == Choice.Paper))
            {
                result = "You win!";
                playerScore++;
            }
            else
            {
                result = "Computer wins!";
                computerScore++;
            }

            MessageBox.Show(
                $"You chose {playerChoice}, computer chose {computerChoice}.\n{result}\n\n" +
                $"Score:\nYou: {playerScore}\nComputer: {computerScore}\nTies: {tieScore}"
            );
        }

        private void button4_Click(object sender, EventArgs e)
        {
            playerScore = 0;
            computerScore = 0;
            tieScore = 0;
            MessageBox.Show("Scores have been reset.\n\nScore:\nYou: 0\nComputer: 0\nTies: 0");
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }
}
