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
        // Ensure the ListBox is populated when the form loads
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (listBox1.Items.Count == 0)
            {
                listBox1.Items.Add(Choice.Rock.ToString());
                listBox1.Items.Add(Choice.Paper.ToString());
                listBox1.Items.Add(Choice.Scissors.ToString());
            }
        }

        // Update button5_Click to handle button7 visibility and text
        private void button5_Click(object sender, EventArgs e)
        {
            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Enter a new choice (e.g., Lizard, Spock):",
                "Add New Choice",
                ""
            );

            if (!string.IsNullOrWhiteSpace(input))
            {
                input = input.Trim();
                // Prevent duplicates 
                bool exists = false;
                foreach (var item in listBox1.Items)
                {
                    if (string.Equals(item.ToString(), input, StringComparison.OrdinalIgnoreCase))
                    {
                        exists = true;
                        break;
                    }
                }
                if (!exists)
                {
                    listBox1.Items.Add(input);
                    MessageBox.Show($"Choice '{input}' added.");

        
                    int customChoices = listBox1.Items.Count - 3;

                    if (customChoices == 1)
                    {
              
                        button6.Visible = true;
                        button6.Text = input;
                    }
                    else if (customChoices == 2)
                    {

                        button7.Visible = true;
                        button7.Text = input;
                    }
                }
                else
                {
                    MessageBox.Show($"Choice '{input}' already exists.");
                }
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // Play round with the first custom choice
            int customIndex = 3; 
            if (listBox1.Items.Count > customIndex)
            {
                string customChoice = listBox1.Items[customIndex].ToString();
                PlayCustomRound(customChoice);
            }
        }

  
        private void PlayCustomRound(string playerCustomChoice)
        {
            // Get all choices from the listBox
            var choices = listBox1.Items.Cast<string>().ToList();
            var rnd = new Random();
            string computerChoice = choices[rnd.Next(choices.Count)];

            string result;
            if (string.Equals(playerCustomChoice, computerChoice, StringComparison.OrdinalIgnoreCase))
            {
                result = "It's a tie!";
                tieScore++;
            }
            else
            {
                
                bool playerWins = rnd.Next(2) == 0;
                if (playerWins)
                {
                    result = "You win!";
                    playerScore++;
                }
                else
                {
                    result = "Computer wins!";
                    computerScore++;
                }
            }

            MessageBox.Show(
                $"You chose {playerCustomChoice}, computer chose {computerChoice}.\n{result}\n\n" +
                $"Score:\nYou: {playerScore}\nComputer: {computerScore}\nTies: {tieScore}"
            );
        }

        private void button7_Click(object sender, EventArgs e)
        {
            // Play round with the second custom choice
            int customIndex = 4; // Second custom choice is at index 4
            if (listBox1.Items.Count > customIndex)
            {
                string customChoice = listBox1.Items[customIndex].ToString();
                PlayCustomRound(customChoice);
            }
        }
    }
}

