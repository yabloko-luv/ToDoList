using System;
using System.Data;
using System.IO;
using System.Windows.Forms;

namespace ToDoList
{
    public partial class Form1 : System.Windows.Forms.Form
    {
        DataTable toDoList = new DataTable();
        private string fileWithTasks = "tasks.txt"; // файл в котором хранятся все задачи, ОН СОЗДАН ОТДЕЛЬНО В КОРНЕВОЙ ПАПКЕ
        bool isEditing = false; // отслеживает меняем ли мы название/описание задачи

        public Form1()
        {
            InitializeComponent();
            InitializeDataTable();
            LoadData();
        }

        private void InitializeDataTable() // таблица taskgreed 
        {
            toDoList.Columns.Add("Задача");
            toDoList.Columns.Add("Описание");
            toDoList.Columns.Add("Время добавления");
            tasksGrid.DataSource = toDoList;
        }

        private void LoadData() // функция которая грузит задачи из файла
        {
                var lines = File.ReadAllLines(fileWithTasks);
                foreach (var line in lines)
                {
                    var parts = line.Split('Ÿ');
                    if (parts.Length == 3)
                    {
                        toDoList.Rows.Add(parts[0], parts[1], DateTime.Parse(parts[2]));
                    }
                }
        }
        private void saveTaskButton_Click(object sender, EventArgs e)
        {
            if (isEditing) // смотрим случай изменения существующей задачи
            {
                toDoList.Rows[tasksGrid.CurrentCell.RowIndex]["Задача"] = TaskBox.Text;
                toDoList.Rows[tasksGrid.CurrentCell.RowIndex]["Описание"] = DiscriptionBox.Text;
                toDoList.Rows[tasksGrid.CurrentCell.RowIndex]["Время добавления"] = DateTime.Now; 
            }
            else // добавляем новую задачу
            {
                toDoList.Rows.Add(TaskBox.Text, DiscriptionBox.Text, DateTime.Now);
            }
            TaskBox.Text = ""; 
            DiscriptionBox.Text = "";
            isEditing = false;
        }

        private void changeTaskButton_Click(object sender, EventArgs e) // кнопка изменения задачи
        {
            if (tasksGrid.CurrentCell.RowIndex >= 0) //-1 - это заголовки таблицы, поэтому от 0 начинаем
            {
                isEditing = true;
                TaskBox.Text = toDoList.Rows[tasksGrid.CurrentCell.RowIndex]["Задача"].ToString();
                DiscriptionBox.Text = toDoList.Rows[tasksGrid.CurrentCell.RowIndex]["Описание"].ToString();
            }
        }

        private void tasksGrid_CellClick(object sender, DataGridViewCellEventArgs e) // клик на задачу - завершение с подтверждением
        {
            if (e.RowIndex >= 0) // тоже самое, что и кнопка изменения, чтобы мы не вызывали заверешение задачи при клике на заголовок
            {
                DialogResult result = MessageBox.Show("Завершить задачу?", "Подтверждение",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    toDoList.Rows.RemoveAt(e.RowIndex);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e) // закрыли форму - вызвали сохранение в файл 
        {
            SaveData();
        }

        private void SaveData() /*/ функция сохранения задач в файл, просто преобразуем столбец в строку и сохраняем в файл
                                 * через | чтобы потом разделить их в функции LoadData
                                 */
        {
            {
                using (StreamWriter writer = new StreamWriter(fileWithTasks))
                {
                    foreach (DataRow row in toDoList.Rows)
                    {
                            string task = row["Задача"].ToString();
                            string description = row["Описание"].ToString();
                            string createDate = row["Время добавления"].ToString();

                            string line = $"{task}Ÿ{description}Ÿ{createDate}";
                            writer.WriteLine(line);
                    }
                }
            }
        }
    }
}