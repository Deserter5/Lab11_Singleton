using System;
using System.Windows.Forms;

namespace Task3
{
    public partial class Form1 : Form
    {
        private string previousText_ = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            string currentText = richTextBox1.Text;
            int caretIndex = richTextBox1.SelectionStart;
            int line = richTextBox1.GetLineFromCharIndex(caretIndex) + 1;
            int column = caretIndex - richTextBox1.GetFirstCharIndexFromLine(line - 1) + 1;

            if (currentText.Length > previousText_.Length && caretIndex > 0)
            {
                char addedChar = currentText[caretIndex - 1];
                EventLogger.Instance.Log(line, column, TextEventType.CharAdded, addedChar);
            }
            else if (currentText.Length < previousText_.Length)
            {
                int removedIndex = Math.Min(caretIndex, previousText_.Length - 1);
                char removedChar = previousText_[removedIndex];
                EventLogger.Instance.Log(line, column, TextEventType.CharRemoved, removedChar);
            }

            this.Text = EventLogger.Instance.GetLastEntry();
            previousText_ = currentText;
        }
    }
}