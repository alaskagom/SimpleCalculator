namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        private bool isEvaluated = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // 숫자 및 소수점 버튼 이벤트 연결
            btn5.Click += InputButton_Click;
            btn6.Click += InputButton_Click;
            btn7.Click += InputButton_Click;
            btn9.Click += InputButton_Click;
            btn10.Click += InputButton_Click;
            btn11.Click += InputButton_Click;
            btn13.Click += InputButton_Click;
            btn14.Click += InputButton_Click;
            btn15.Click += InputButton_Click;
            btn18.Click += InputButton_Click;
            btn19.Click += InputButton_Click;

            // 연산자 버튼 이벤트 연결
            btn16.Click += InputButton_Click;
            btn12.Click += InputButton_Click;
            btn8.Click += InputButton_Click;
            btn4.Click += InputButton_Click;

            // 괄호 버튼 이벤트 연결
            btn21.Click += InputButton_Click; // (
            btn22.Click += InputButton_Click; // )

            // 기타 버튼
            btn20.Click += EqualsButton_Click;
            btn2.Click += ClearButton_Click;
            btn1.Click += ClearEntryButton_Click;
            btn3.Click += DeleteButton_Click;
        }

        private void InputButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            // 계산이 완료된 직후 새로운 버튼을 눌렀을 경우
            if (isEvaluated)
            {
                if (btn.Text == "+" || btn.Text == "-" || btn.Text == "×" || btn.Text == "÷")
                {
                    // 연산자를 누르면 이전 결과에서 이어서 계산
                    txtb1.Text = txtb2.Text; 
                }
                else
                {
                    // 숫자를 누르면 새로 시작
                    txtb1.Text = ""; 
                }
                isEvaluated = false;
            }

            // 앞의 0 제거 로직
            if (txtb1.Text == "0" && btn.Text != ".")
                txtb1.Text = "";

            txtb1.Text += btn.Text;
            txtb2.Text = txtb1.Text;
        }

        private void EqualsButton_Click(object sender, EventArgs e)
        {
            try
            {
                // 화면의 '×', '÷' 기호를 C# 계산용 기호로 치환
                // 키보드로 입력한 괄호 '(', ')' 역시 완벽히 지원합니다.
                string expression = txtb1.Text.Replace("×", "*").Replace("÷", "/");

                // 괄호 앞뒤로 생략된 곱셈 기호 복원 (예: 2(9+3) -> 2*(9+3))
                expression = System.Text.RegularExpressions.Regex.Replace(expression, @"(\d)(\()", "$1*(");
                expression = System.Text.RegularExpressions.Regex.Replace(expression, @"(\))(\d)", ")*$1");
                expression = expression.Replace(")(", ")*(");

                // DataTable.Compute 메서드를 사용해 사칙연산 우선순위 및 괄호를 완벽히 처리
                System.Data.DataTable table = new System.Data.DataTable();
                var result = table.Compute(expression, string.Empty);

                txtb1.Text += " = " + result.ToString();
                txtb2.Text = result.ToString();
                isEvaluated = true;
            }
            catch
            {
                // 잘못된 수식일 때 오류 처리
                txtb2.Text = "Error";
                isEvaluated = true;
            }
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            txtb1.Text = "";
            txtb2.Text = "0";
            isEvaluated = false;
        }

        private void ClearEntryButton_Click(object sender, EventArgs e)
        {
            txtb1.Text = "";
            txtb2.Text = "0";
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            if (isEvaluated) return;

            if (txtb1.Text.Length > 0)
            {
                txtb1.Text = txtb1.Text.Substring(0, txtb1.Text.Length - 1);
            }

            if (txtb1.Text == "")
            {
                txtb1.Text = "0";
            }
            txtb2.Text = txtb1.Text;
        }
    }
}
