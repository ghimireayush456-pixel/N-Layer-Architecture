using System.Windows.Forms;

namespace PizzaMaker
{
    public class FrmPizzaMaker : Form
    {
        public FrmPizzaMaker()
        {
            this.Text = "Pizza Maker"; // Window title
            this.Width = 400;
            this.Height = 200;

            // Create a label to display the welcome message
            Label welcomeLabel = new Label();
            welcomeLabel.Text = "Welcome to Pizza Maker";
            welcomeLabel.AutoSize = true;
            welcomeLabel.Font = new System.Drawing.Font("Arial", 14);
            welcomeLabel.Location = new System.Drawing.Point(50, 70); // Position in the window

            // Add the label to the form
            this.Controls.Add(welcomeLabel);
        }
    }
}