using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace StudentRegistration
{
    public partial class StudentRegistration : Form
    {
        public Student EditingStudent = null;

        public StudentRegistration()
        {
            InitializeComponent();
        }

        // LOAD DATA FOR EDIT
        public void LoadStudentData(Student student)
        {
            EditingStudent = student;

            textBox1.Text = student.FirstName;
            textBox2.Text = student.LastName;
            textBox3.Text = student.MiddleInitial;
            dateTimePicker1.Value = student.Birthdate;
            comboBox1.Text = student.Gender;
            textBox4.Text = student.Address;
            comboBox2.Text = student.Course;
            textBox5.Text = student.Year;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<Student> students = StudentHelper.LoadStudents();

            if (EditingStudent == null)
            {
                Student newStudent = new Student()
                {
                    FirstName = textBox1.Text,
                    LastName = textBox2.Text,
                    MiddleInitial = textBox3.Text,
                    Birthdate = dateTimePicker1.Value,
                    Gender = comboBox1.Text,
                    Address = textBox4.Text,
                    Course = comboBox2.Text,
                    Year = textBox5.Text
                };

                students.Add(newStudent);
            }
            else
            {
                EditingStudent.FirstName = textBox1.Text;
                EditingStudent.LastName = textBox2.Text;
                EditingStudent.MiddleInitial = textBox3.Text;
                EditingStudent.Birthdate = dateTimePicker1.Value;
                EditingStudent.Gender = comboBox1.Text;
                EditingStudent.Address = textBox4.Text;
                EditingStudent.Course = comboBox2.Text;
                EditingStudent.Year = textBox5.Text;
            }

            StudentHelper.SaveStudents(students);

            MessageBox.Show("Saved!");
            this.Close();
        }
    }
}