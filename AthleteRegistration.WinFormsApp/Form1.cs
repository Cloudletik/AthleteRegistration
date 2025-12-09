using System;
using System.Windows.Forms;
using AthleteRegistration.Model;


namespace AthleteRegistration.WinFormsApp
{
    public partial class Form1 : Form
    {
        private AthleteLogic logic;  // ссылка логики

        public Form1()
        {
            InitializeComponent();
            logic = new AthleteLogic();  // инициализация
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadInitialData();  // загрузка тест данных
            SetupDataGridView();  // настройка таблицы
        }

        // загрузка начальных данных 
        private void LoadInitialData()
        {
            logic.LoadAllData();
            RefreshGrid();
        }

        // настройки DataGridView
        private void SetupDataGridView()
        {
            dgvAthletes.AutoGenerateColumns = true;
            dgvAthletes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAthletes.MultiSelect = false;
            dgvAthletes.ReadOnly = true;
            dgvAthletes.AllowUserToAddRows = false;
            dgvAthletes.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightBlue;
        }

        // обновление табл
        private void RefreshGrid()
        {
            dgvAthletes.DataSource = null;
            dgvAthletes.DataSource = logic.GetAllAthletes();
        }

        // очистка
        private void ClearInputFields()
        {
            txtId.Clear();
            txtFullName.Clear();
            txtGender.Clear();
            txtWeight.Clear();
            txtSportType.Clear();
        }

        // эдд
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtWeight.Text, out double weight) && !string.IsNullOrEmpty(txtFullName.Text))
            {
                logic.AddAthlete(txtFullName.Text, txtGender.Text, weight, txtSportType.Text);
                RefreshGrid();
                ClearInputFields();
                MessageBox.Show("Спортсмен добавлен!");
            }
            else
            {
                MessageBox.Show("Заполните ФИО и вес!");
            }
        }

        // рефреш
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id) && double.TryParse(txtWeight.Text, out double weight))
            {
                if (logic.UpdateAthlete(id, txtFullName.Text, txtGender.Text, weight, txtSportType.Text))
                {
                    RefreshGrid();
                    MessageBox.Show("Спортсмен обновлен!");
                }
                else
                {
                    MessageBox.Show("Не найден!");
                }
            }
            else
            {
                MessageBox.Show("Неверный ID или вес!");
            }
        }

        // делит
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtId.Text, out int id))
            {
                if (logic.DeleteAthlete(id))
                {
                    RefreshGrid();
                    ClearInputFields();
                    MessageBox.Show("Спортсмен удален!");
                }
                else
                {
                    MessageBox.Show("Не найден!");
                }
            }
            else
            {
                MessageBox.Show("Введите ID!");
            }
        }

        // б/ф груп по виду спорта
        private void btnGroup_Click(object sender, EventArgs e)
        {
            var groups = logic.GroupAthletesBySportType();
            string result = "Группировка по виду спорта:\n\n";
            foreach (var group in groups)
            {
                result += $"{group.Key} ({group.Value.Count}):\n";
                foreach (var athlete in group.Value)
                {
                    result += $"  - {athlete}\n";
                }
                result += "\n";
            }
            MessageBox.Show(result, "Группировка");
        }

        // б/ф груп по категориям
        private void btnCount_Click(object sender, EventArgs e)
        {
            var counts = logic.CountAthletesByCategory();
            string result = "Подсчет по категориям:\n\n";
            foreach (var count in counts)
            {
                result += $"{count.Key}: {count.Value} спортсменов\n";
            }
            MessageBox.Show(result, "Подсчет");
        }

        // клир
        private void btnClearSelection_Click(object sender, EventArgs e)
        {
            ClearInputFields();
            dgvAthletes.ClearSelection();
        }

        // заполнение полей при выборе в табл
        private void dgvAthletes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAthletes.SelectedRows.Count > 0)
            {
                var selected = dgvAthletes.SelectedRows[0].DataBoundItem as Athlete;
                if (selected != null)
                {
                    txtId.Text = selected.Id.ToString();
                    txtFullName.Text = selected.FullName;
                    txtGender.Text = selected.Gender;
                    txtWeight.Text = selected.Weight.ToString("F1");
                    txtSportType.Text = selected.SportType;
                }
            }
        }
    }
}