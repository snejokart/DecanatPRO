using BusinessLogic;
using DataAccessLayer; // Подключаем слой доступа к данным
using Model;

namespace ViewWinForms
{
    public partial class Form1 : Form
    {
        // 1. Создаем репозиторий Dapper (работа с БД)
        private readonly IRepository repository = new DapperRepository();

        // 2. Объявляем логику
        private Logic logic;

        public Form1()
        {
            InitializeComponent();

            // 3. Передаем репозиторий в логику
            logic = new Logic(repository);

            dataGridView1.Columns.Add("Name", "ФИО");
            dataGridView1.Columns.Add("Speciality", "Специальность");
            dataGridView1.Columns.Add("Group", "Группа");
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            RefreshGrid();
        }

        void RefreshGrid()
        {
            var rows = logic.GetTableRows();
            dataGridView1.Rows.Clear();
            foreach (var row in rows)
            {
                dataGridView1.Rows.Add(row[0], row[1], row[2]);
            }
            label1.Text = "Всего студентов: " + logic.Count;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            if (form.ShowDialog() == DialogResult.OK)
            {
                logic.AddStudent(form.StudentName, form.Speciality, form.Group);
                RefreshGrid();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Выберите студента в таблице.");
                return;
            }

            int index = dataGridView1.CurrentRow.Index;

            if (MessageBox.Show("Удалить выбранного студента?", "Удаление", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                logic.DeleteAt(index);
                RefreshGrid();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 form = new Form3(logic.GetHistogram());
            form.ShowDialog();
        }
    }
}