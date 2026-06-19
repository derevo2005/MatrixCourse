using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MatrixInversion
{
    public partial class Form1 : Form
    {
        
        private NumericUpDown? _numSize;
        private DataGridView?  _gridInput;
        private DataGridView?  _gridResult;
        private Button?        _btnRandom;
        private Button?        _btnCalculate;
        private Button?        _btnClear;
        private Button?        _btnSave;
        private ComboBox?      _comboMethod;
        private Label?         _lblTime;
        private Label?         _lblComplexity;
        private Label?         _lblOperations;

        private readonly List<IMatrixSolver> _solvers = new List<IMatrixSolver>
        {
            new GaussSolver(),
            new BlockSolver()
        };

        public Form1()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            Text          = "Обернення матриці - Курсова робота";
            Size          = new Size(1300, 640);
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize   = new Size(900, 500);

            Label lblSize = new Label
            {
                Text     = "Розмірність:",
                Location = new Point(20, 20),
                AutoSize = true
            };

            _numSize = new NumericUpDown
            {
                Location = new Point(120, 18),
                Width    = 50,
                Minimum  = 2,
                Maximum  = 10,
                Value    = 3
            };
            _numSize.ValueChanged += (s, e) => UpdateGridSize();

            Label lblMethod = new Label
            {
                Text     = "Метод:",
                Location = new Point(190, 20),
                AutoSize = true
            };

            _comboMethod = new ComboBox
            {
                Location      = new Point(250, 18),
                Width         = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (IMatrixSolver solver in _solvers)
                _comboMethod.Items.Add(solver.MethodName);
            _comboMethod.SelectedIndex = 0;

            _btnRandom = new Button
            {
                Text    = "Випадкові числа",
                Location = new Point(465, 15),
                AutoSize = true,
                Padding  = new Padding(5)
            };
            _btnRandom.Click += BtnRandom_Click;

            _btnCalculate = new Button
            {
                Text     = "Обчислити",
                Location = new Point(620, 15),
                AutoSize = true,
                Padding  = new Padding(5)
            };
            _btnCalculate.Click += BtnCalculate_Click;

            _btnClear = new Button
            {
                Text     = "Очистити",
                Location = new Point(720, 15),
                AutoSize = true,
                Padding  = new Padding(5)
            };
            _btnClear.Click += BtnClear_Click;

            _btnSave = new Button
            {
                Text     = "Зберегти файл",
                Location = new Point(820, 15),
                AutoSize = true,
                Padding  = new Padding(5)
            };
            _btnSave.Click += BtnSave_Click;

            _lblTime = new Label
            {
                Text     = "Час виконання: 0 мс",
                Location = new Point(20, 500),
                AutoSize = true,
                Font     = new Font("Arial", 10, FontStyle.Bold)
            };

            _lblOperations = new Label
            {
                Text     = "Кількість елементарних операцій: 0",
                Location = new Point(20, 525),
                AutoSize = true,
                Font     = new Font("Arial", 10, FontStyle.Bold)
            };

            _lblComplexity = new Label
            {
                Text      = "Теоретична часова складність: O(n³)",
                Location  = new Point(20, 550),
                AutoSize  = true,
                Font      = new Font("Arial", 10, FontStyle.Italic),
                ForeColor = Color.Gray
            };

            _gridInput  = CreateGrid(20, 70);
            _gridResult = CreateGrid(650, 70);
            _gridResult.ReadOnly = true;

            Controls.Add(lblSize);
            Controls.Add(_numSize);
            Controls.Add(lblMethod);
            Controls.Add(_comboMethod);
            Controls.Add(_btnRandom);
            Controls.Add(_btnCalculate);
            Controls.Add(_btnClear);
            Controls.Add(_btnSave);
            Controls.Add(_lblTime);
            Controls.Add(_lblOperations);
            Controls.Add(_lblComplexity);
            Controls.Add(_gridInput);
            Controls.Add(_gridResult);

            Resize += Form1_Resize;
            UpdateGridSize();
        }

        private DataGridView CreateGrid(int x, int y)
        {
            return new DataGridView
            {
                Location              = new Point(x, y),
                Size                  = new Size(600, 400),
                AllowUserToAddRows    = false,
                RowHeadersVisible     = false,
                ColumnHeadersVisible  = false
            };
        }

        private void UpdateGridSize()
        {
            if (_numSize == null || _gridInput == null || _gridResult == null) return;

            int size = (int)_numSize.Value;

            _gridInput.RowCount    = size;
            _gridInput.ColumnCount = size;
            _gridResult.RowCount   = size;
            _gridResult.ColumnCount = size;

            _gridInput.AutoSizeColumnsMode  = DataGridViewAutoSizeColumnsMode.Fill;
            _gridResult.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                {
                    _gridInput.Rows[i].Cells[j].Value  = "0";
                    _gridResult.Rows[i].Cells[j].Value = "";
                }
        }

        private void BtnRandom_Click(object? sender, EventArgs e)
        {
            if (_numSize == null || _gridInput == null) return;

            int    size = (int)_numSize.Value;
            Matrix mat  = new Matrix(size);
            mat.FillRandom();

            for (int i = 0; i < size; i++)
                for (int j = 0; j < size; j++)
                    _gridInput.Rows[i].Cells[j].Value = mat.GetElement(i, j).ToString();
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            UpdateGridSize();
            if (_lblTime       != null) _lblTime.Text       = "Час виконання: 0 мс";
            if (_lblOperations != null) _lblOperations.Text = "Кількість елементарних операцій: 0";
        }

        private void BtnCalculate_Click(object? sender, EventArgs e)
        {
            if (_numSize == null || _gridInput == null || _gridResult == null ||
                _comboMethod == null || _lblTime == null || _lblOperations == null) return;

            int    size = (int)_numSize.Value;
            Matrix mat  = new Matrix(size);

            try
            {
                for (int i = 0; i < size; i++)
                {
                    for (int j = 0; j < size; j++)
                    {
                        string? raw = _gridInput.Rows[i].Cells[j].Value?.ToString();

                        if (!MatrixValidator.TryParse(raw, out double val))
                            throw new FormatException(
                                $"Некоректне значення у рядку {i + 1}, стовпці {j + 1}. Вводьте лише числа!");

                        mat.SetElement(i, j, val);
                    }
                }

                IMatrixSolver solver = _solvers[_comboMethod.SelectedIndex];

                Stopwatch stopwatch = Stopwatch.StartNew();
                double[,] result    = solver.Compute(mat, out long operationCount);
                stopwatch.Stop();

                _lblTime.Text       = $"Час виконання: {stopwatch.Elapsed.TotalMilliseconds:0.0000} мс";
                _lblOperations.Text = $"Кількість елементарних операцій: {operationCount:N0}";

                for (int i = 0; i < size; i++)
                    for (int j = 0; j < size; j++)
                        _gridResult.Rows[i].Cells[j].Value =
                            Math.Round(result[i, j], 4).ToString();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Помилка обчислення",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Помилка обчислення",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_numSize == null || _gridResult == null) return;

            int size = (int)_numSize.Value;

            if (_gridResult.Rows.Count == 0 ||
                _gridResult.Rows[0].Cells.Count == 0 ||
                _gridResult.Rows[0].Cells[0].Value == null ||
                _gridResult.Rows[0].Cells[0].Value?.ToString() == "")
            {
                MessageBox.Show("Спочатку обчисліть матрицю!", "Увага",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SaveFileDialog dlg = new SaveFileDialog
            {
                Filter   = "Text files (*.txt)|*.txt|All files (*.*)|*.*",
                Title    = "Зберегти обернену матрицю",
                FileName = "InverseMatrix.txt"
            };

            if (dlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using StreamWriter writer = new StreamWriter(dlg.FileName);
                    writer.WriteLine("--- Обернена матриця ---");

                    for (int i = 0; i < size; i++)
                    {
                        string rowText = "";
                        for (int j = 0; j < size; j++)
                            rowText += _gridResult.Rows[i].Cells[j].Value?.ToString() + "\t";
                        writer.WriteLine(rowText);
                    }

                    MessageBox.Show("Файл успішно збережено!", "Успіх",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("Не вдалося зберегти файл.", "Помилка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Form1_Resize(object? sender, EventArgs e)
        {
            if (_gridInput == null || _gridResult == null ||
                _lblTime == null || _lblComplexity == null || _lblOperations == null) return;

            const int padding      = 20;
            const int topOffset    = 70;
            const int bottomOffset = 150;

            int availableWidth = ClientSize.Width - (padding * 3);
            int gridWidth      = Math.Max(availableWidth / 2, 200);
            int gridHeight     = Math.Max(ClientSize.Height - topOffset - bottomOffset, 200);

            _gridInput.Location  = new Point(padding, topOffset);
            _gridInput.Size      = new Size(gridWidth, gridHeight);
            _gridResult.Location = new Point(padding * 2 + gridWidth, topOffset);
            _gridResult.Size     = new Size(gridWidth, gridHeight);

            int labelsTop = ClientSize.Height - 95;
            _lblTime.Location       = new Point(padding, labelsTop);
            _lblOperations.Location = new Point(padding, labelsTop + 25);
            _lblComplexity.Location = new Point(padding, labelsTop + 50);
        }
    }
}
