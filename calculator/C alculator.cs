using System.Text;
using System.Windows.Forms;
using System.Drawing;
using System.ComponentModel;
using System.Collections.Generic;
using System.Linq;
using System;
using System.Threading.Tasks;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Security.Cryptography;

namespace calculator
{
    public partial class calculator : Form
    {
        private decimal valuefirst = 0.0m;
        private decimal valuesecond = 0.0m;
        private decimal result = 0.0m;
        private string operators = "+";
        public calculator()
        {
            InitializeComponent();
        }
        private void zerobtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "0")
            {
                textBox1.Text = "0";

            }
            else
            {
                textBox1.Text += "0";
            }

        }
        public void point_Click(object sender, EventArgs e)
        {
            if (!textBox1.Text.Contains("."))
            {
                textBox1.Text += ".";
            }

        }

        private void onebtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "1")
            {
                textBox1.Text = "1";

            }
            else
            {
                textBox1.Text += "1";
            }

        }

        private void twobtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "2")
            {
                textBox1.Text = "2";

            }
            else
            {
                textBox1.Text += "2";
            }
        }

        private void threebtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "3")
            {
                textBox1.Text = "3";

            }
            else
            {
                textBox1.Text += "3";
            }
        }

        private void fourbtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "4")
            {
                textBox1.Text = "4";

            }
            else
            {
                textBox1.Text += "4";
            }
        }

        private void fivebtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "5")
            {
                textBox1.Text = "5";

            }
            else
            {
                textBox1.Text += "5";
            }
        }

        private void sixbtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "6")
            {
                textBox1.Text = "6";

            }
            else
            {
                textBox1.Text += "6";
            }
        }

        private void sevenbtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "7")
            {
                textBox1.Text = "7";

            }
            else
            {
                textBox1.Text += "7";
            }
        }

        private void eightbtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "8")
            {
                textBox1.Text = "8";

            }
            else
            {
                textBox1.Text += "8";
            }
        }

        private void ninebtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "9")
            {
                textBox1.Text = "9";

            }
            else
            {
                textBox1.Text += "9";

            }
        }

        private void plusminusbtn_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Contains("-"))
            {
                textBox1.Text = textBox1.Text.Trim('-');
            }
            else
            {
                textBox1.Text = "-" + textBox1.Text;
            }
        }

        private void minusbtn_Click(object sender, EventArgs e)
        {
            valuefirst = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Clear();
            operators = "-";
        }

        private void plusbtn_Click(object sender, EventArgs e)
        {

            valuefirst = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Clear();
            operators = "+";
        }

        private void dividebtn_Click(object sender, EventArgs e)
        {

            valuefirst = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Clear();
            operators = "/";
        }

        private void multiplybtn_Click(object sender, EventArgs e)
        {

            valuefirst = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Clear();
            operators = "*";
        }

        private void modbtn_Click(object sender, EventArgs e)
        {

            valuefirst = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Clear();
            operators = "%";
        }

        private void totalbtn_Click(object sender, EventArgs e)
        {
            switch (operators)
            {
                case "+":
                    valuesecond = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                    result = valuefirst + valuesecond;
                    textBox1.Text = result.ToString();
                    break;
                case "-":
                    valuesecond = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                    result = valuefirst - valuesecond;
                    textBox1.Text = result.ToString();
                    break;
                case "*":
                    valuesecond = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                    result = valuefirst * valuesecond;
                    textBox1.Text = result.ToString();
                    break;
                case "/":
                    valuesecond = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                    if (valuesecond != 0)
                    {
                        result = valuefirst / valuesecond;
                        textBox1.Text = result.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Cannot divide by zero.");
                        textBox1.Clear();
                    }
                    break;
                case "%":
                    valuesecond = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                    if (valuesecond != 0)
                    {
                        result = valuefirst % valuesecond;
                        textBox1.Text = result.ToString();
                    }
                    else
                    {
                        MessageBox.Show("Cannot divide by zero.");
                        textBox1.Clear();
                    }
                    break;
                case "^":
                    valuesecond = decimal.Parse(textBox1.Text.Replace(',', '.'), CultureInfo.InvariantCulture);
                    try
                    {
                        // Cast to double for Math.Pow, then back to decimal
                        result = (decimal)Math.Pow((double)valuefirst, (double)valuesecond);
                        textBox1.Text = result.ToString();
                    }
                    catch
                    {
                        MessageBox.Show("Invalid input or result too large.");
                        textBox1.Clear();
                    }
                    break;


            }
        }

        private void clearbtn_Click(object sender, EventArgs e)
        {
            valuefirst = 0.0m;
            valuesecond = 0.0m;
            textBox1.Text = "0";

        }

        private void powerbtn_Click(object sender, EventArgs e)
        {
            valuefirst = decimal.Parse(textBox1.Text, CultureInfo.InvariantCulture);
            textBox1.Clear();
            operators = "^";
        }

        private void sqrtbtn_Click(object sender, EventArgs e)
        {

            try
            {
                // Trim whitespace and check for empty input
                string inputText = textBox1.Text.Trim();
                if (string.IsNullOrEmpty(inputText))
                {
                    MessageBox.Show("Please enter a number first.");
                    return;
                }

                // Parse with culture awareness
                decimal input = decimal.Parse(inputText, NumberStyles.Any, CultureInfo.InvariantCulture);

                // Check for negative numbers
                if (input < 0)
                {
                    MessageBox.Show("Cannot calculate square root of a negative number.",
                                  "Math Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Warning);
                    textBox1.Clear();
                    return;
                }

                // Calculate square root (decimal has no native Sqrt, so we use double)
                double result = Math.Sqrt((double)input);

                // Format the output nicely:
                // - No trailing zeros for whole numbers
                // - Reasonable precision for decimals
                textBox1.Text = result.ToString("0.###############", CultureInfo.InvariantCulture);
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number.",
                              "Input Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                textBox1.Clear();
            }
            catch (OverflowException)
            {
                MessageBox.Show("The number is too large.",
                              "Input Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                textBox1.Clear();
            }

        }

        private void sinBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double number = double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                double result = Math.Sin(number); // Calculates sine (radians)
                textBox1.Text = result.ToString("0.###############");
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid number format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
            }
        }
        private void cosBtn_Click(object sender, EventArgs e)
        {
            try
            {
                double number = double.Parse(textBox1.Text, CultureInfo.InvariantCulture);
                double result = Math.Cos(number); // Calculates cosine (radians)
                textBox1.Text = result.ToString("0.###############");
            }
            catch (FormatException)
            {
                MessageBox.Show("Invalid number format.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                textBox1.Clear();
            }
        }

    }
}

