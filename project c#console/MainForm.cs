using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Educational_course
{
    public partial class MainForm : Form
    {
        private List<Student> students = new List<Student>();
        private string filePath = "students_data.txt";

        public MainForm()
        {
            InitializeComponent();
            LoadDataFromFile();
            RefreshStudentList();
            
            // Populate ComboBox
            cmbLevel.DataSource = Enum.GetValues(typeof(CourseLevel));
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                string name = txtName.Text;
                if (string.IsNullOrWhiteSpace(name))
                {
                    MessageBox.Show("Please enter a name.");
                    return;
                }

                if (!int.TryParse(txtID.Text, out int id))
                {
                    MessageBox.Show("Please enter a valid ID.");
                    return;
                }

                if (!double.TryParse(txtGrade.Text, out double grade))
                {
                    MessageBox.Show("Please enter a valid grade.");
                    return;
                }

                CourseLevel level = (CourseLevel)cmbLevel.SelectedItem;

                students.Add(new Student(name, id, grade, level));
                RefreshStudentList();
                ClearInputs();
                
                MessageBox.Show("Student added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                using (StreamWriter sw = new StreamWriter(filePath))
                {
                    foreach (var student in students)
                    {
                        sw.WriteLine(student.tofileformat());
                    }
                }
                MessageBox.Show("Data saved successfully.");
            }
            catch (IOException ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}");
            }
        }

        private void RefreshStudentList()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students.Select(s => new 
            {
                s.id,
                s.name,
                s.Grade,
                s.Level
            }).ToList();
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtID.Clear();
            txtGrade.Clear();
            cmbLevel.SelectedIndex = 0;
        }

        private void LoadDataFromFile()
        {
            if (File.Exists(filePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        string[] data = line.Split(',');
                        if (data.Length == 4)
                        {
                            students.Add(new Student(
                                data[1],
                                int.Parse(data[0]),
                                double.Parse(data[2]),
                                (CourseLevel)Enum.Parse(typeof(CourseLevel), data[3])));
                        }
                    }
                }
                catch (Exception) { }
            }
        }
    }
}
