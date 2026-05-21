namespace BookNest
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            timer1.Start();  
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            panel4.Width += 6;  
            if (panel4.Width >= 960)  
            {
                timer1.Stop();

                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide();
            }
        }
    }
}
