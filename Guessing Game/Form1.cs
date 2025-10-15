using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Guessing_Game
{
    public partial class Form1 : Form

    {
        int secretNumber;
        Random ranGen = new Random();
        public Form1()
        {
            InitializeComponent();
            secretNumber = ranGen.Next(1, 101);
        }

        private void titleLabel_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {





        }

        private void guessButton_Click(object sender, EventArgs e)
        {
            try
            {
                int Guess = Convert.ToInt16(userGuessBox.Text);
                if (Guess == secretNumber)
                {
                    feedbackLabel.Text = "You Got It!";

                }
                else if (Guess < secretNumber)

                {
                    feedbackLabel.Text = "Too Low";

                }
                else
                {
                    feedbackLabel.Text = "Too High";

                }
            }
            catch
            {
                feedbackLabel.Text = "Invalid Number. Try Again";


            }
        }






    }



}
