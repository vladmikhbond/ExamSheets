using ExamSheets.Models;
using System;
using System.Windows.Forms;

namespace ExamSheets
{
    public partial class MainForm : Form
    {
        Sheet _sheet; 
        public MainForm()
        {
            InitializeComponent();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (openDocDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    _sheet = new Sheet(openDocDialog.FileName, dateBox.Text, examRadio.Checked);
                    _sheet.LoadMarks(dataBox.Text.Trim());

                    messageBox.Text = _sheet.WriteMarks();
                    System.Diagnostics.Process.Start(_sheet.OutputPath);
                }
                catch (Exception ex)
                {
                    messageBox.Text += "\r\n" + ex.Message;
                }
            }
        }

        private void contentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            messageBox.Text =
@"В документі повинні бути таблиці з кількістю рядків > 5.
Дві перші будуть заповнені оцінками, в третій буде резюме.
Рядки 3-й таблиці: 1-Не з'явилося, 2-Відмінно, 3-Добре, 4-Задовільно, 5-Незадовільно, 7-Зараховано, 8-Незараховано

1.Заповніть поле дати і оберіть вид контролю.
2.Заповніть поле оцінок (Прізвище\tОцінка\n).
3.Відкрийте відомість (.doc або .docx) через меню File/Open.
4.Видаліть червоний рядок, якщо він є, з початку створеного документа.
";
        }
    }
}
