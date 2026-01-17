using System;
using System.IO;
using System.Windows.Forms;

namespace WinForm_GradeProcessing
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Wire up event handlers
            button_ProcessInput.Click += button_ProcessInput_Click;
            button_SaveStudentGrades.Click += button_SaveStudentGrades_Click;
            button3.Click += button3_Click;
            button3.MouseEnter += OnMouseEnterButton3;
            button3.MouseLeave += Button3_MouseLeave;


            // Make output textboxes read-only
            textBox_TotalGrade.ReadOnly = true;
            textBox_Average.ReadOnly = true;
            textBox_LetterGrade.ReadOnly = true;
            textBox_Distinction.ReadOnly = true;
        }

        //private void Button3_MouseEnter(object sender, EventArgs e)
        //{
        //    throw new NotImplementedException();
        //}

        private void OnMouseEnterButton3(object sender, EventArgs e)
        {
            button3.BackColor = System.Drawing.Color.Red;
            button3.ForeColor = System.Drawing.Color.White;
        }

        private void Button3_MouseLeave(object sender, EventArgs e)
        {
            button3.BackColor = System.Drawing.Color.FromArgb(240, 240, 240); // Default color
            button3.ForeColor = System.Drawing.Color.Black;
        }

        private void button_ProcessInput_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that all input fields are filled
                if (string.IsNullOrWhiteSpace(textBox_Grade1.Text) ||
                    string.IsNullOrWhiteSpace(textBox_Grade2.Text) ||
                    string.IsNullOrWhiteSpace(textBox_Grade3.Text))
                {
                    MessageBox.Show("Please enter all three grades.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Parse and validate grades
                if (!int.TryParse(textBox_Grade1.Text, out int grade1) ||
                    !int.TryParse(textBox_Grade2.Text, out int grade2) ||
                    !int.TryParse(textBox_Grade3.Text, out int grade3))
                {
                    MessageBox.Show("Please enter valid numeric values for all grades.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate grade ranges (0-100)
                if (grade1 < 0 || grade1 > 100 || grade2 < 0 || grade2 > 100 ||
                    grade3 < 0 || grade3 > 100)
                {
                    MessageBox.Show("Grades must be between 0 and 100.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Calculate Total Grade
                int totalGrade = grade1 + grade2 + grade3;
                textBox_TotalGrade.Text = totalGrade.ToString("F2");

                // Calculate Average Grade
                int averageGrade = totalGrade / 3;
                textBox_Average.Text = averageGrade.ToString("F2");

                // Determine Letter Grade
                string letterGrade = DetermineLetterGrade(averageGrade);
                textBox_LetterGrade.Text = letterGrade;

                // Determine Distinction
                string distinction = DetermineDistinction(averageGrade);
                textBox_Distinction.Text = distinction;

                MessageBox.Show("Grades processed successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string DetermineLetterGrade(double average)
        {
            if (average >= 90) return "A";
            else if (average >= 80) return "B";
            else if (average >= 70) return "C";
            else if (average >= 60) return "D";
            else return "F";
        }

        private string DetermineDistinction(double average)
        {
            if (average >= 90) return "Excellent";
            else if (average >= 80) return "Good";
            else if (average >= 70) return "Satisfactory";
            else if (average >= 60) return "Needs Improvement";
            else return "Fail";
        }

        private void button_SaveStudentGrades_Click(object sender, EventArgs e)
        {
            try
            {
                // Request saving confirmation
                DialogResult result = MessageBox.Show(
                    "Do you want to save the student grades to CSV file?",
                    "Save Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Validate all input data
                    if (!ValidateAllData())
                    {
                        return;
                    }

                    // Save to CSV file
                    SaveToCSV();

                    MessageBox.Show("Student grades saved successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Clear all fields after successful save
                    ClearAllFields();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearAllFields()
        {
            // Clear Course Unit fields
            textBox_CourseID.Clear();
            textBox_CourseName.Clear();

            // Clear Student fields
            textBox_StudentID.Clear();
            textBox_Firstname.Clear();
            textBox_Lastname.Clear();

            // Clear Grade Input fields
            textBox_Grade1.Clear();
            textBox_Grade2.Clear();
            textBox_Grade3.Clear();

            // Clear Output fields
            textBox_TotalGrade.Clear();
            textBox_Average.Clear();
            textBox_LetterGrade.Clear();
            textBox_Distinction.Clear();

            // Set focus to the first field for easy data entry
            textBox_CourseID.Focus();
        }

        private bool ValidateAllData()
        {
            // Validate input fields are not empty
            if (string.IsNullOrWhiteSpace(textBox_CourseID.Text) ||
                string.IsNullOrWhiteSpace(textBox_CourseName.Text) ||
                string.IsNullOrWhiteSpace(textBox_StudentID.Text) ||
                string.IsNullOrWhiteSpace(textBox_Firstname.Text) ||
                string.IsNullOrWhiteSpace(textBox_Lastname.Text) ||
                string.IsNullOrWhiteSpace(textBox_Grade1.Text) ||
                string.IsNullOrWhiteSpace(textBox_Grade2.Text) ||
                string.IsNullOrWhiteSpace(textBox_Grade3.Text))
            {
                MessageBox.Show("Please fill in all required fields.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate numeric fields
            if (!double.TryParse(textBox_Grade1.Text, out double grade1) ||
                !double.TryParse(textBox_Grade2.Text, out double grade2) ||
                !double.TryParse(textBox_Grade3.Text, out double grade3))
            {
                MessageBox.Show("Please enter valid numeric values for all grades.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate output fields are calculated
            if (string.IsNullOrWhiteSpace(textBox_TotalGrade.Text) ||
                string.IsNullOrWhiteSpace(textBox_Average.Text) ||
                string.IsNullOrWhiteSpace(textBox_LetterGrade.Text) ||
                string.IsNullOrWhiteSpace(textBox_Distinction.Text))
            {
                MessageBox.Show("Please process the input first by clicking 'Process Input' button.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Validate output numeric fields
            if (!double.TryParse(textBox_TotalGrade.Text, out _) ||
                !double.TryParse(textBox_Average.Text, out _))
            {
                MessageBox.Show("Calculated values are not valid. Please reprocess the input.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }


        // Save to CSV Document

        private void SaveToCSV()
        {
            string fileName = @"C:\WinForm_ddoocpgp\StudentGrades.csv";
            bool fileExists = File.Exists(fileName);

            // Generate RecordID by concatenating Unit ID and Student ID
            string recordID = textBox_CourseID.Text + textBox_StudentID.Text;

            using (StreamWriter writer = new StreamWriter(fileName, true))
            {
                // if file doesn't exist write the header
                if (!fileExists)
                {
                    writer.WriteLine("RecordID,Unit ID,Unit Name,Student ID,Student FName,Student LName,Grade1,Grade2,Grade3,Total Grade,Average,Letter Grade,Distinction");
                }

                // Write the student data
                string line = $"{recordID},{textBox_CourseID.Text},{textBox_CourseName.Text}," +
                             $"{textBox_StudentID.Text},{textBox_Firstname.Text},{textBox_Lastname.Text}," +
                             $"{textBox_Grade1.Text},{textBox_Grade2.Text},{textBox_Grade3.Text}," +
                             $"{textBox_TotalGrade.Text},{textBox_Average.Text}," +
                             $"{textBox_LetterGrade.Text},{textBox_Distinction.Text}";

                writer.WriteLine(line);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Exit Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // Keep existing event handlers from designer
        private void label3_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox_Lastname_TextChanged(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void label13_Click(object sender, EventArgs e) { }

        private void button3_Click_1(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label14_Click(object sender, EventArgs e)
        {

        }
    } // End of class Form1

} // End of namespace WinForm_GradeProcessing 