namespace ScoreCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<int> scores = new List<int>();

        private void btnAdd_Click(object sender, EventArgs e)
        {

               

            try
            {
                int score = Convert.ToInt32(txtScore.Text);

                scores. Add(score);

                int total = 0;                                                 
                foreach (int s in scores)
                {
                    total += s;
                }
                int average = total / scores.Count();

                txtScoreTotal.Text = total.ToString();
                txtScoreCount.Text = scores.Count.ToString();
                txtAverage.Text = average.ToString();

                txtScore.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.GetType().ToString());
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
           scores.Clear();

            txtScore.Text = "";
            txtScoreTotal.Text = "";
            txtScoreCount.Text = "";
            txtAverage.Text = "";

            txtScore.Focus();
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string scoresString = "";

            scores.Sort();

            foreach (int s in scores)
            {
              if (s != 0)
                {
                    scoresString += s.ToString() + "\n";
                }
            }
            MessageBox.Show(scoresString, "Sorted Scores");
            txtScore.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}