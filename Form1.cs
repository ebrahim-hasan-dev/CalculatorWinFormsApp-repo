using System;
using System.Windows.Forms;



namespace Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        bool IsAllowedToAppendDot()
        {
            for (int i = label1.Text.Length - 1; i >= 0; i--)
            {
                if (label1.Text[i] == '.')
                {
                    return false;
                }
                else if (label1.Text[i] == '+' || label1.Text[i] == '-' || label1.Text[i] == '×' || label1.Text[i] == '÷' || label1.Text[i] == '(')
                {
                    string tmp = label1.Text.Trim();

                    return char.IsDigit(tmp[tmp.Length - 1]);
                }
            }
            return true;
        }

        void HandleLabel1Text(string number)
        {
            if (label1.Text == "0")
            {
                label1.Text = number;
            }
            else
            {
                string tump = label1.Text.Trim();

                if (tump[tump.Length - 1] != ')')
                    label1.Text += number;
            }
        }

        bool IsLastAppendMathOperation()
        {
            string tmp = label1.Text.Trim();

            return tmp[tmp.Length - 1] == '+' || tmp[tmp.Length - 1] == '-' || tmp[tmp.Length - 1] == '÷' || tmp[tmp.Length - 1] == '×' || tmp[tmp.Length - 1] == '.' || tmp[tmp.Length - 1] == '(';
        }

        private void Three_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("3");
        }

        private void Add_Click(object sender, EventArgs e)
        {
            if (!IsLastAppendMathOperation())
                label1.Text += " + ";
        }

        private void Two_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("2");
        }

        private void Equale_Click(object sender, EventArgs e)
        {
            if (!IsLastAppendMathOperation())
            {
                string result = label1.Text.Replace("÷", "/");
                result = result.Replace("×", "*");

                result = clsConvertInfexToPostfix.ConvertInfixToPostfix(result);

                label2.Text = clsExpressionEvaluation.PerformExpressionEvaluation(result).ToString();
            }
        }

        private void One_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("1");
        }

        private void Four_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("4");
        }

        private void Five_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("5");
        }

        private void Six_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("6");
        }

        private void Seven_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("7");
        }

        private void Eight_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("8");
        }

        private void Nine_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("9");
        }

        private void Zero_Click(object sender, EventArgs e)
        {
            HandleLabel1Text("0");
        }

        private void Clear_Click(object sender, EventArgs e)
        {
            label1.Text = "0";
            label2.Text = "";
        }

        private void Subtract_Click(object sender, EventArgs e)
        {
            if (!IsLastAppendMathOperation())
                label1.Text += " - ";
        }

        private void Divide_Click(object sender, EventArgs e)
        {
            if (!IsLastAppendMathOperation())
                label1.Text += " ÷ ";
        }

        private void Multiply_Click(object sender, EventArgs e)
        {
            if (!IsLastAppendMathOperation())
                label1.Text += " × ";
        }

        private void ArcOpining_Click(object sender, EventArgs e)
        {
            if (label1.Text == "0")
                label1.Text = "( ";

            else if (IsLastAppendMathOperation())
                label1.Text += " ( ";
        }

        private void ArcLock_Click(object sender, EventArgs e)
        {
            if (!IsLastAppendMathOperation())
                label1.Text += " ) ";
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if (label1.Text != "0" && label1.Text.Length > 0)
            {
                if (label1.Text.Length <= 1)
                {
                    label1.Text = "0";
                    label2.Text = "";
                    return;
                }
                else if (label1.Text[label1.Text.Length - 1] == ' ')
                {
                    label1.Text = label1.Text.Remove(label1.Text.Length - 2);

                    while (label1.Text.Length > 0 && label1.Text[label1.Text.Length - 1] == ' ')
                    {
                        label1.Text = label1.Text.Remove(label1.Text.Length - 1);
                    }
                }
                else
                {
                    label1.Text = label1.Text.Remove(label1.Text.Length - 1);
                }

                if (label1.Text.Length <= 1)
                {
                    label1.Text = "0";
                    label2.Text = "";
                }
            }
            
        }

        private void Dot_Click(object sender, EventArgs e)
        {
            if (IsAllowedToAppendDot())
            {
                label1.Text += ".";
            }
        }
        
    
    }
}
