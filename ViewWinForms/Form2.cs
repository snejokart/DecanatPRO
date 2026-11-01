using BusinessLogic;

namespace ViewWinForms
{
    public partial class Form2 : Form
    {
        public string StudentName { get { return textBox1.Text; } }
        public string Speciality { get { return textBox2.Text; } }
        public string Group { get { return textBox3.Text; } }

        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Logic.IsNameValid(textBox1.Text))
            {
                MessageBox.Show("ФИО не может быть пустым.");
                DialogResult = DialogResult.None;
            }
        }
    }
}
