namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private int operand1 = 0;
        private int operand2 = 0;
        private string operatorSymbol = "";
        private bool isOperatorClicked = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 숫자 버튼 이벤트 연결
            btn5.Click += NumberButton_Click;  // 7
            btn6.Click += NumberButton_Click;  // 8
            btn7.Click += NumberButton_Click;  // 9
            btn9.Click += NumberButton_Click;  // 4
            btn10.Click += NumberButton_Click; // 5
            btn11.Click += NumberButton_Click; // 6
            btn13.Click += NumberButton_Click; // 1
            btn14.Click += NumberButton_Click; // 2
            btn15.Click += NumberButton_Click; // 3
            btn18.Click += NumberButton_Click; // 0

            // 연산자 버튼 이벤트 연결
            btn16.Click += OperatorButton_Click; // +
            btn12.Click += OperatorButton_Click; // -
            btn8.Click += OperatorButton_Click;  // ×
            btn4.Click += OperatorButton_Click;  // ÷

            // 기타 버튼
            btn20.Click += EqualsButton_Click;   // =
            btn2.Click += ClearButton_Click;     // C
            btn1.Click += ClearEntryButton_Click; // CE
            btn3.Click += DeleteButton_Click;    // del
        }

        private void NumberButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (txtb2.Text == "0" || isOperatorClicked)
            {
                txtb2.Text = "";
                isOperatorClicked = false;
            }

            // 첫 번째 방법: 문자열 덧셈 연산자 사용
            // txtb2.Text = txtb2.Text + btn.Text;

            // 두 번째 방법: 복합 대입 연산자 사용
            txtb2.Text += btn.Text;
        }

        private void OperatorButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (!string.IsNullOrEmpty(txtb2.Text))
                operand1 = int.Parse(txtb2.Text);

            operatorSymbol = btn.Text;
            txtb1.Text = operand1.ToString() + " " + operatorSymbol;
            isOperatorClicked = true;
        }

        private void EqualsButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtb2.Text))
                operand2 = int.Parse(txtb2.Text);

            int result = 0;

            switch (operatorSymbol)
            {
                case "+":
                    result = operand1 + operand2;
                    break;
                case "-":
                    result = operand1 - operand2;
                    break;
                case "×":
                    result = operand1 * operand2;
                    break;
                case "÷":
                    if (operand2 != 0)
                        result = operand1 / operand2;
                    break;
            }

            txtb1.Text = operand1.ToString() + " " + operatorSymbol + " " + operand2.ToString() + " =";
            txtb2.Text = result.ToString();
            isOperatorClicked = true;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            txtb1.Text = "";
            txtb2.Text = "0";
            operand1 = 0;
            operand2 = 0;
            operatorSymbol = "";
        }

        private void ClearEntryButton_Click(object sender, EventArgs e)
        {
            txtb2.Text = "0";
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (txtb2.Text.Length > 0)
            {
                txtb2.Text = txtb2.Text.Substring(0, txtb2.Text.Length - 1);
            }

            if (txtb2.Text == "" || txtb2.Text == "-")
            {
                txtb2.Text = "0";
            }
        }
    }
}
