using System;
using System.IO;
using System.Windows.Forms;

namespace DrugDosageCalculator
{
    public partial class BaseCalculationForm : Form
    {
        // Объявление компонентов 
        protected Button btnBack;
        protected Button btnSave;
        protected Button btnClear;
        protected TextBox txtResult;
        protected Label lblResult;

        public BaseCalculationForm()
        {
            // Вызов метода инициализации из дизайнера
            InitializeComponent();
        }

        protected virtual void btnBack_Click(object sender, EventArgs e)
        {
            MainMenuForm mainMenu = new MainMenuForm();
            mainMenu.Show();
            this.Hide();
        }

        protected virtual void btnClear_Click(object sender, EventArgs e)
        {
            ClearAllFields();
            if (txtResult != null) txtResult.Clear();
            if (btnSave != null) btnSave.Enabled = false;
        }

        protected virtual void ClearAllFields()
        {
            // Переопределяется в дочерних формах
        }

        protected virtual void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";
                saveFileDialog.DefaultExt = "txt";
                saveFileDialog.FileName = $"Расчет_{DateTime.Now:yyyyMMdd_HHmmss}";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string content = 
                                   $"║     КАЛЬКУЛЯТОР ДОЗИРОВКИ ЛЕКАРСТВ     ║\n" +
                                   $"Дата расчета: {DateTime.Now:dd.MM.yyyy HH:mm:ss}\n" +
                                   $"Тип расчета: {this.Text}\n" +
                                   $"{new string('═', 50)}\n\n" +
                                   $"{txtResult.Text}\n\n" +
                                   $"{new string('═', 50)}\n" +
                                   $"Программа \"Калькулятор дозировки лекарств\"";

                    File.WriteAllText(saveFileDialog.FileName, content, System.Text.Encoding.UTF8);
                    MessageBox.Show("✅ Результат успешно сохранен!", "Сохранение",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"❌ Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected void ShowResult(string result)
        {
            if (txtResult != null)
            {
                txtResult.Text = result;
                if (btnSave != null) btnSave.Enabled = true;
            }
        }

        protected bool ValidateInputs(params TextBox[] textBoxes)
        {
            foreach (var textBox in textBoxes)
            {
                if (textBox != null && string.IsNullOrWhiteSpace(textBox.Text))
                {
                    MessageBox.Show("Заполните все поля!", "Предупреждение",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
            return true;
        }

        protected double ParseDouble(TextBox textBox)
        {
            if (textBox != null && double.TryParse(textBox.Text, out double result))
            {
                return result;
            }
            throw new Exception($"Некорректное значение в поле {textBox?.Name ?? "Unknown"}");
        }
    }
}