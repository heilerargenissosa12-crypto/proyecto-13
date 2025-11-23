using System;
using System.Drawing;
using System.Windows.Forms;

namespace proyecto_13
{
    public class MathQuiz : Form
    {
        private Label questionLabel, scoreLabel, timerLabel;
        private TextBox answerBox;
        private Button submitButton; // Removí el botón "Siguiente"
        private Timer quizTimer;
        private int score = 0;
        private int timeLeft = 30;
        private int num1, num2, correctAnswer;
        private string operation;
        private bool answered = false;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MathQuiz());
        }

        public MathQuiz()
        {
            BuildQuiz();
        }

        private void BuildQuiz()
        {
            this.Text = "Juego de Matemáticas - Proyecto 13";
            this.Size = new Size(500, 350);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.LightBlue;

            // Título
            Label titleLabel = new Label();
            titleLabel.Text = "🎯 Quiz de Matemáticas";
            titleLabel.Font = new Font("Arial", 16, FontStyle.Bold);
            titleLabel.Location = new Point(120, 20);
            titleLabel.Size = new Size(250, 30);
            titleLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Pregunta
            questionLabel = new Label();
            questionLabel.Font = new Font("Arial", 24, FontStyle.Bold);
            questionLabel.Location = new Point(150, 70);
            questionLabel.Size = new Size(200, 40);
            questionLabel.TextAlign = ContentAlignment.MiddleCenter;

            // Respuesta
            answerBox = new TextBox();
            answerBox.Location = new Point(200, 130);
            answerBox.Size = new Size(100, 30);
            answerBox.Font = new Font("Arial", 14);
            answerBox.TextAlign = HorizontalAlignment.Center;
            answerBox.KeyPress += AnswerBox_KeyPress;

            // Botón Enviar (SOLO UN BOTÓN)
            submitButton = new Button();
            submitButton.Text = "Enviar Respuesta";
            submitButton.Location = new Point(180, 180);
            submitButton.Size = new Size(140, 35);
            submitButton.BackColor = Color.DodgerBlue;
            submitButton.ForeColor = Color.White;
            submitButton.Font = new Font("Arial", 10, FontStyle.Bold);
            submitButton.Click += SubmitButton_Click;

            // Puntuación
            scoreLabel = new Label();
            scoreLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            scoreLabel.Location = new Point(50, 230);
            scoreLabel.Size = new Size(150, 25);
            scoreLabel.Text = "Puntuación: 0";

            // Temporizador
            timerLabel = new Label();
            timerLabel.Font = new Font("Arial", 12, FontStyle.Bold);
            timerLabel.Location = new Point(300, 230);
            timerLabel.Size = new Size(150, 25);
            timerLabel.Text = "Tiempo: 30s";

            // Timer del quiz
            quizTimer = new Timer();
            quizTimer.Interval = 1000;
            quizTimer.Tick += QuizTimer_Tick;

            this.Controls.AddRange(new Control[] {
                titleLabel, questionLabel, answerBox, submitButton,
                scoreLabel, timerLabel
            });

            StartNewGame();
        }

        private void AnswerBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13) // Enter
                CheckAnswer();

            // Permitir solo números y tecla de borrar
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
                e.Handled = true;
        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            CheckAnswer();
        }

        private void StartNewGame()
        {
            score = 0;
            timeLeft = 30;
            scoreLabel.Text = "Puntuación: 0";
            timerLabel.Text = "Tiempo: 30s";
            answered = false;
            GenerateQuestion();
            quizTimer.Start();
        }

        private void GenerateQuestion()
        {
            Random rand = new Random();
            num1 = rand.Next(1, 20);
            num2 = rand.Next(1, 20);

            string[] operations = { "+", "-", "×" };
            operation = operations[rand.Next(operations.Length)];

            switch (operation)
            {
                case "+":
                    correctAnswer = num1 + num2;
                    break;
                case "-":
                    // Asegurar que el resultado no sea negativo
                    if (num2 > num1)
                    {
                        int temp = num1;
                        num1 = num2;
                        num2 = temp;
                    }
                    correctAnswer = num1 - num2;
                    break;
                case "×":
                    correctAnswer = num1 * num2;
                    break;
            }

            questionLabel.Text = $"{num1} {operation} {num2} = ?";
            answerBox.Clear();
            answerBox.Focus();
            answered = false;
        }

        private void CheckAnswer()
        {
            if (answered) return; // Evitar múltiples respuestas

            if (string.IsNullOrWhiteSpace(answerBox.Text))
            {
                MessageBox.Show("Por favor ingresa una respuesta", "Campo vacío",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(answerBox.Text, out int userAnswer))
            {
                answered = true;

                if (userAnswer == correctAnswer)
                {
                    score += 10;
                    scoreLabel.Text = $"Puntuación: {score}";
                    scoreLabel.ForeColor = Color.Green;

                    // Mensaje de éxito
                    MessageBox.Show($"¡Correcto! +10 puntos\n{num1} {operation} {num2} = {correctAnswer}",
                        "¡Bien hecho!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    scoreLabel.ForeColor = Color.Red;
                    MessageBox.Show($"Incorrecto. La respuesta correcta es: {correctAnswer}\n{num1} {operation} {num2} = {correctAnswer}",
                        "Sigue intentando", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                // Generar nueva pregunta después de 1 segundo
                Timer delayTimer = new Timer();
                delayTimer.Interval = 1000;
                delayTimer.Tick += (s, e) => {
                    delayTimer.Stop();
                    GenerateQuestion();
                };
                delayTimer.Start();
            }
            else
            {
                MessageBox.Show("Por favor ingresa un número válido", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                answerBox.Focus();
                answerBox.SelectAll();
            }
        }

        private void QuizTimer_Tick(object sender, EventArgs e)
        {
            timeLeft--;
            timerLabel.Text = $"Tiempo: {timeLeft}s";

            // Cambiar color cuando el tiempo sea bajo
            if (timeLeft <= 10)
            {
                timerLabel.ForeColor = Color.Red;
                if (timeLeft <= 5)
                {
                    timerLabel.BackColor = Color.Yellow;
                }
            }

            if (timeLeft <= 0)
            {
                quizTimer.Stop();
                MessageBox.Show($"¡Tiempo terminado!\nPuntuación final: {score}",
                    "Juego Terminado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);

                // Preguntar si quiere jugar otra vez
                DialogResult result = MessageBox.Show($"¿Quieres jugar otra vez?\nPuntuación: {score}",
                    "Juego Terminado", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                    StartNewGame();
                else
                    this.Close();
            }
        }
    }
}