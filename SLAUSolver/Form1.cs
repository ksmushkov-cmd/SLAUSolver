using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExcelDataReader;

namespace SLAUSolver
{
    public partial class Form1 : Form
    {
        private double[] _lastX; // Последний найденный вектор X
        private int _lastN;

        public Form1()
        {
            InitializeComponent();
            SetupGrid(3); // По умолчанию матрица 3x3
            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        }

        // НАСТРОЙКА ТАБЛИЦ

        private void SetupGrid(int n)
        {
            dgvMatrix.Columns.Clear();
            dgvMatrix.Rows.Clear();

            for (int i = 0; i < n; i++)
                dgvMatrix.Columns.Add($"c{i}", $"x{i + 1}");

            // Последняя колонка - для вектора B
            dgvMatrix.Columns.Add("B", "B");

            for (int i = 0; i < n; i++)
                dgvMatrix.Rows.Add();

            _lastN = n;
        }

        // ГЕНЕРАЦИЯ И ОЧИСТКА

        private void menuGenerate_Click(object sender, EventArgs e)
        {
            // Спрашиваем у пользователя размер матрицы
            string input = Prompt.ShowDialog("Введите размер матрицы N (от 2 до 50):", "Генерация матрицы");
            if (string.IsNullOrWhiteSpace(input)) return;

            if (!int.TryParse(input, out int n) || n < 2 || n > 50)
            {
                MessageBox.Show("Некорректный размер. Введите целое число от 2 до 50.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var rand = new Random();
            SetupGrid(n);

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    // Генерируем числа от -10 до 10 с двумя знаками после запятой
                    dgvMatrix.Rows[i].Cells[j].Value = Math.Round(rand.NextDouble() * 20 - 10, 2).ToString(CultureInfo.InvariantCulture);
                }
                // Заполняем вектор B
                dgvMatrix.Rows[i].Cells[n].Value = Math.Round(rand.NextDouble() * 20 - 10, 2).ToString(CultureInfo.InvariantCulture);
            }

            rtbResult.Clear();
            rtbResult.AppendText($"Сгенерирована матрица {n}x{n}.\r\n");
        }

        private void menuClear_Click(object sender, EventArgs e)
        {
            dgvMatrix.Rows.Clear();
            dgvMatrix.Columns.Clear();
            rtbResult.Clear();
            _lastX = null;
            SetupGrid(3); // Сброс к 3x3
        }

        private void menuExit_Click(object sender, EventArgs e) => Close();

        // РАСЧЕТ (АСИНХРОННЫЙ)

        private async void menuCalculate_Click(object sender, EventArgs e)
        {
            rtbResult.Clear();
            _lastX = null;

            if (!TryReadMatrix(out double[,] A, out double[] B))
                return;

            int n = A.GetLength(0);
            _lastN = n;

            if (!chkGauss.Checked && !chkJordanGauss.Checked && !chkCramer.Checked)
            {
                MessageBox.Show("Выберите хотя бы один метод.", "Ошибка");
                return;
            }

            rtbResult.AppendText($"Матрица {n}x{n}. Начинаем расчет...\r\n\r\n");

            // Запускаем задачи асинхронно, чтобы не вешать интерфейс
            var tasks = new List<Task>();
            double[] resultX = null;
            string methodName = "";

            try
            {
                if (chkGauss.Checked)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        var sw = Stopwatch.StartNew();
                        double[] X = SolveGauss(A, B);
                        sw.Stop();
                        lock (rtbResult)
                        {
                            rtbResult.Invoke((MethodInvoker)delegate {
                                AppendResult("Гаусс", X, sw.Elapsed.TotalMilliseconds);
                            });
                        }
                        resultX = X; methodName = "Гаусс";
                    }));
                }

                if (chkJordanGauss.Checked)
                {
                    tasks.Add(Task.Run(() =>
                    {
                        var sw = Stopwatch.StartNew();
                        double[] X = SolveJordanGauss(A, B);
                        sw.Stop();
                        lock (rtbResult)
                        {
                            rtbResult.Invoke((MethodInvoker)delegate {
                                AppendResult("Жордан-Гаусс", X, sw.Elapsed.TotalMilliseconds);
                            });
                        }
                        resultX = X; methodName = "Жордан-Гаусс";
                    }));
                }

                if (chkCramer.Checked && n <= 10) // Крамер работает долго для больших N
                {
                    tasks.Add(Task.Run(() =>
                    {
                        var sw = Stopwatch.StartNew();
                        double[] X = SolveCramer(A, B);
                        sw.Stop();
                        lock (rtbResult)
                        {
                            rtbResult.Invoke((MethodInvoker)delegate {
                                AppendResult("Крамер", X, sw.Elapsed.TotalMilliseconds);
                            });
                        }
                        resultX = X; methodName = "Крамер";
                    }));
                }
                else if (chkCramer.Checked && n > 10)
                {
                    rtbResult.AppendText("Метод Крамера пропущен (N > 10, слишком долго).\r\n");
                }

                await Task.WhenAll(tasks);

                // Сохраняем последний X для экспорта
                if (resultX != null)
                {
                    _lastX = resultX;
                }
            }
            catch (Exception ex)
            {
                rtbResult.AppendText($"Ошибка при расчете: {ex.Message}\r\n");
            }
        }

        private void AppendResult(string method, double[] X, double timeMs)
        {
            rtbResult.AppendText($"[{method}]\r\n");
            rtbResult.AppendText($"Время: {timeMs:F3} мс\r\n");

            var sb = new StringBuilder();
            for (int i = 0; i < X.Length; i++)
            {
                sb.Append($"x{i + 1} = {X[i]:F6}   ");
                if ((i + 1) % 4 == 0) sb.Append("\r\n");
            }
            rtbResult.AppendText(sb.ToString() + "\r\n" + new string('-', 50) + "\r\n");
        }

        // МЕТОДЫ РЕШЕНИЯ ====================

        private double[] SolveGauss(double[,] A, double[] B)
        {
            int n = A.GetLength(0);
            double[,] m = (double[,])A.Clone();
            double[] b = (double[])B.Clone();

            // Прямой ход
            for (int i = 0; i < n; i++)
            {
                // Поиск ведущего элемента
                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                    if (Math.Abs(m[k, i]) > Math.Abs(m[maxRow, i])) maxRow = k;

                SwapRows(m, b, i, maxRow);

                if (Math.Abs(m[i, i]) < 1e-12)
                    throw new Exception("Матрица вырождена (деление на ноль).");

                for (int k = i + 1; k < n; k++)
                {
                    double factor = m[k, i] / m[i, i];
                    for (int j = i; j < n; j++) m[k, j] -= factor * m[i, j];
                    b[k] -= factor * b[i];
                }
            }

            // Обратный ход
            double[] x = new double[n];
            for (int i = n - 1; i >= 0; i--)
            {
                double sum = 0;
                for (int j = i + 1; j < n; j++) sum += m[i, j] * x[j];
                x[i] = (b[i] - sum) / m[i, i];
            }
            return x;
        }

        private double[] SolveJordanGauss(double[,] A, double[] B)
        {
            int n = A.GetLength(0);
            double[,] m = (double[,])A.Clone();
            double[] b = (double[])B.Clone();

            for (int i = 0; i < n; i++)
            {
                int maxRow = i;
                for (int k = i + 1; k < n; k++)
                    if (Math.Abs(m[k, i]) > Math.Abs(m[maxRow, i])) maxRow = k;
                SwapRows(m, b, i, maxRow);

                if (Math.Abs(m[i, i]) < 1e-12) throw new Exception("Матрица вырождена.");

                double diag = m[i, i];
                for (int j = i; j < n; j++) m[i, j] /= diag;
                b[i] /= diag;

                for (int k = 0; k < n; k++)
                {
                    if (k == i) continue;
                    double factor = m[k, i];
                    for (int j = i; j < n; j++) m[k, j] -= factor * m[i, j];
                    b[k] -= factor * b[i];
                }
            }
            return b;
        }

        private double[] SolveCramer(double[,] A, double[] B)
        {
            int n = A.GetLength(0);
            double detA = Determinant(A);
            if (Math.Abs(detA) < 1e-12) throw new Exception("Матрица вырождена (детерминант = 0).");

            double[] x = new double[n];
            for (int i = 0; i < n; i++)
            {
                double[,] Ai = (double[,])A.Clone();
                for (int j = 0; j < n; j++) Ai[j, i] = B[j];
                x[i] = Determinant(Ai) / detA;
            }
            return x;
        }

        // ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ

        private double Determinant(double[,] m)
        {
            int n = m.GetLength(0);
            if (n == 1) return m[0, 0];
            if (n == 2) return m[0, 0] * m[1, 1] - m[0, 1] * m[1, 0];

            double det = 0;
            for (int j = 0; j < n; j++)
            {
                double[,] minor = new double[n - 1, n - 1];
                for (int i = 1; i < n; i++)
                    for (int k = 0, c = 0; k < n; k++)
                    {
                        if (k == j) continue;
                        minor[i - 1, c] = m[i, k];
                        c++;
                    }
                det += Math.Pow(-1, j) * m[0, j] * Determinant(minor);
            }
            return det;
        }

        private void SwapRows(double[,] m, double[] b, int r1, int r2)
        {
            if (r1 == r2) return;
            int n = m.GetLength(1);
            for (int j = 0; j < n; j++) { double t = m[r1, j]; m[r1, j] = m[r2, j]; m[r2, j] = t; }
            double tb = b[r1]; b[r1] = b[r2]; b[r2] = tb;
        }

        private bool TryReadMatrix(out double[,] A, out double[] B)
        {
            A = null; B = null;
            int n = dgvMatrix.Rows.Count;
            if (n < 2) { MessageBox.Show("Матрица должна быть не меньше 2x2.", "Ошибка"); return false; }

            A = new double[n, n];
            B = new double[n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    string s = dgvMatrix.Rows[i].Cells[j].Value?.ToString();
                    if (!TryParseDouble(s, out double val)) { MessageBox.Show($"Некорректное значение в ячейке [{i + 1}, {j + 1}].", "Ошибка"); return false; }
                    A[i, j] = val;
                }

                string sb = dgvMatrix.Rows[i].Cells[n].Value?.ToString();
                if (!TryParseDouble(sb, out double bVal)) { MessageBox.Show($"Некорректное значение в столбце B (строка {i + 1}).", "Ошибка"); return false; }
                B[i] = bVal;
            }
            return true;
        }

        private static bool TryParseDouble(string s, out double v)
        {
            s = (s ?? "").Trim().Replace(',', '.');
            return double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v);
        }

        // ==================== ЗАГРУЗКА / ЭКСПОРТ ====================

        private void menuLoadExcel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog() { Filter = "Excel Files|*.xls;*.xlsx" })
            {
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        using (var stream = File.Open(ofd.FileName, FileMode.Open, FileAccess.Read))
                        using (var reader = ExcelReaderFactory.CreateReader(stream))
                        {
                            var result = reader.AsDataSet().Tables[0];
                            int n = result.Rows.Count;
                            SetupGrid(n);
                            for (int i = 0; i < n; i++)
                            {
                                for (int j = 0; j <= n; j++) // n+1 колонок (с B)
                                    dgvMatrix.Rows[i].Cells[j].Value = result.Rows[i][j]?.ToString();
                            }
                        }
                    }
                    catch (Exception ex) { MessageBox.Show("Ошибка Excel: " + ex.Message); }
                }
            }
        }

        private void menuSaveExcel_Click(object sender, EventArgs e)
        {
            if (_lastX == null) { MessageBox.Show("Сначала выполните расчет."); return; }

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "CSV (Excel)|*.csv" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var sb = new StringBuilder();
                    int n = _lastN;
                    sb.AppendLine("Матрица A и вектор B:");
                    for (int i = 0; i < n; i++)
                    {
                        for (int j = 0; j < n; j++)
                            sb.Append(dgvMatrix.Rows[i].Cells[j].Value + ";");
                        sb.AppendLine(dgvMatrix.Rows[i].Cells[n].Value.ToString());
                    }
                    sb.AppendLine("\r\nВектор X:");
                    for (int i = 0; i < n; i++) sb.AppendLine($"x{i + 1} = {_lastX[i]:F6}");

                    File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Сохранено.");
                }
            }
        }

        private async void menuLoadGoogle_Click(object sender, EventArgs e)
        {
            string url = Prompt.ShowDialog("Ссылка на Google Table (CSV):", "Загрузка");
            if (string.IsNullOrEmpty(url)) return;
            if (url.Contains("/edit")) url = url.Replace("/edit", "/export?format=csv");

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string csv = await client.GetStringAsync(url);
                    string[] lines = csv.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                    int n = lines.Length;
                    SetupGrid(n);
                    for (int i = 0; i < n; i++)
                    {
                        string[] parts = lines[i].Split(new[] { ',', ';' });
                        for (int j = 0; j <= n; j++)
                            dgvMatrix.Rows[i].Cells[j].Value = parts[j].Trim();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка Google: " + ex.Message); }
        }

        private void menuSaveGoogle_Click(object sender, EventArgs e)
        {
            if (_lastX == null) { MessageBox.Show("Сначала выполните расчет."); return; }
            // Google Table не имеет прямого API для записи без OAuth, 
            // но по заданию достаточно скопировать CSV в буфер или сохранить файл.
            MessageBox.Show("Для экспорта в Google Table скопируйте результат из окна результатов или сохраните в CSV через 'Экспорт в Excel'.", "Инфо");
        }
    }

    // Вспомогательный класс для диалогового окна
    public static class Prompt
    {
        public static string ShowDialog(string text, string caption)
        {
            Form prompt = new Form() { Width = 500, Height = 150, Text = caption, StartPosition = FormStartPosition.CenterScreen };
            Label lbl = new Label() { Left = 10, Top = 20, Text = text, Width = 460 };
            TextBox txt = new TextBox() { Left = 10, Top = 45, Width = 460 };
            Button btnOk = new Button() { Text = "OK", Left = 350, Width = 100, Top = 75, DialogResult = DialogResult.OK };
            prompt.Controls.Add(lbl); prompt.Controls.Add(txt); prompt.Controls.Add(btnOk);
            prompt.AcceptButton = btnOk;
            return prompt.ShowDialog() == DialogResult.OK ? txt.Text.Trim() : "";
        }
    }
}