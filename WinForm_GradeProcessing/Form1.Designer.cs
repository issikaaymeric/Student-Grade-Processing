namespace WinForm_GradeProcessing
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.textBox_CourseID = new System.Windows.Forms.TextBox();
            this.textBox_Grade1 = new System.Windows.Forms.TextBox();
            this.textBox_Lastname = new System.Windows.Forms.TextBox();
            this.textBox_Firstname = new System.Windows.Forms.TextBox();
            this.textBox_StudentID = new System.Windows.Forms.TextBox();
            this.textBox_CourseName = new System.Windows.Forms.TextBox();
            this.textBox_Grade3 = new System.Windows.Forms.TextBox();
            this.textBox_Grade2 = new System.Windows.Forms.TextBox();
            this.button_SaveStudentGrades = new System.Windows.Forms.Button();
            this.button_ProcessInput = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.textBox_LetterGrade = new System.Windows.Forms.TextBox();
            this.textBox_Average = new System.Windows.Forms.TextBox();
            this.textBox_TotalGrade = new System.Windows.Forms.TextBox();
            this.textBox_Distinction = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(16, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(92, 33);
            this.label2.TabIndex = 1;
            this.label2.Text = "Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 33);
            this.label3.TabIndex = 2;
            this.label3.Text = "ID :";
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.label4.Location = new System.Drawing.Point(450, 10);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(241, 32);
            this.label4.TabIndex = 3;
            this.label4.Text = "Grade Processing";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 96);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(148, 33);
            this.label6.TabIndex = 5;
            this.label6.Text = "First Name: ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 47);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 33);
            this.label7.TabIndex = 6;
            this.label7.Text = "ID :";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(6, 147);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(152, 33);
            this.label8.TabIndex = 7;
            this.label8.Text = "Last Name : ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(21, 37);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(101, 33);
            this.label10.TabIndex = 9;
            this.label10.Text = "Grade 1";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(21, 99);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(101, 33);
            this.label11.TabIndex = 10;
            this.label11.Text = "Grade 2";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(21, 158);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(101, 33);
            this.label12.TabIndex = 11;
            this.label12.Text = "Grade 3";
            // 
            // textBox_CourseID
            // 
            this.textBox_CourseID.Location = new System.Drawing.Point(82, 88);
            this.textBox_CourseID.Name = "textBox_CourseID";
            this.textBox_CourseID.Size = new System.Drawing.Size(140, 40);
            this.textBox_CourseID.TabIndex = 12;
            // 
            // textBox_Grade1
            // 
            this.textBox_Grade1.Location = new System.Drawing.Point(154, 34);
            this.textBox_Grade1.Name = "textBox_Grade1";
            this.textBox_Grade1.Size = new System.Drawing.Size(100, 40);
            this.textBox_Grade1.TabIndex = 13;
            // 
            // textBox_Lastname
            // 
            this.textBox_Lastname.Location = new System.Drawing.Point(195, 140);
            this.textBox_Lastname.Name = "textBox_Lastname";
            this.textBox_Lastname.Size = new System.Drawing.Size(232, 40);
            this.textBox_Lastname.TabIndex = 14;
            this.textBox_Lastname.TextChanged += new System.EventHandler(this.textBox_Lastname_TextChanged);
            // 
            // textBox_Firstname
            // 
            this.textBox_Firstname.Location = new System.Drawing.Point(195, 93);
            this.textBox_Firstname.Name = "textBox_Firstname";
            this.textBox_Firstname.Size = new System.Drawing.Size(232, 40);
            this.textBox_Firstname.TabIndex = 15;
            // 
            // textBox_StudentID
            // 
            this.textBox_StudentID.Location = new System.Drawing.Point(72, 44);
            this.textBox_StudentID.Name = "textBox_StudentID";
            this.textBox_StudentID.Size = new System.Drawing.Size(166, 40);
            this.textBox_StudentID.TabIndex = 16;
            // 
            // textBox_CourseName
            // 
            this.textBox_CourseName.Location = new System.Drawing.Point(133, 136);
            this.textBox_CourseName.Name = "textBox_CourseName";
            this.textBox_CourseName.Size = new System.Drawing.Size(164, 40);
            this.textBox_CourseName.TabIndex = 17;
            // 
            // textBox_Grade3
            // 
            this.textBox_Grade3.Location = new System.Drawing.Point(154, 155);
            this.textBox_Grade3.Name = "textBox_Grade3";
            this.textBox_Grade3.Size = new System.Drawing.Size(100, 40);
            this.textBox_Grade3.TabIndex = 18;
            // 
            // textBox_Grade2
            // 
            this.textBox_Grade2.Location = new System.Drawing.Point(154, 92);
            this.textBox_Grade2.Name = "textBox_Grade2";
            this.textBox_Grade2.Size = new System.Drawing.Size(100, 40);
            this.textBox_Grade2.TabIndex = 19;
            // 
            // button_SaveStudentGrades
            // 
            this.button_SaveStudentGrades.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_SaveStudentGrades.Location = new System.Drawing.Point(41, 608);
            this.button_SaveStudentGrades.Name = "button_SaveStudentGrades";
            this.button_SaveStudentGrades.Size = new System.Drawing.Size(447, 65);
            this.button_SaveStudentGrades.TabIndex = 20;
            this.button_SaveStudentGrades.Text = "Save Student Grades";
            this.button_SaveStudentGrades.UseVisualStyleBackColor = true;
            // 
            // button_ProcessInput
            // 
            this.button_ProcessInput.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button_ProcessInput.Location = new System.Drawing.Point(41, 539);
            this.button_ProcessInput.Name = "button_ProcessInput";
            this.button_ProcessInput.Size = new System.Drawing.Size(447, 63);
            this.button_ProcessInput.TabIndex = 21;
            this.button_ProcessInput.Text = "Process Input ";
            this.button_ProcessInput.UseVisualStyleBackColor = true;
            this.button_ProcessInput.Click += new System.EventHandler(this.button2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.White;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Red;
            this.button3.Location = new System.Drawing.Point(945, 608);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(94, 65);
            this.button3.TabIndex = 22;
            this.button3.Text = "Exit";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(547, 498);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(134, 33);
            this.label13.TabIndex = 23;
            this.label13.Text = "Distinction";
            this.label13.Click += new System.EventHandler(this.label13_Click);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(546, 326);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(143, 33);
            this.label14.TabIndex = 24;
            this.label14.Text = "Total Grade";
            this.label14.Click += new System.EventHandler(this.label14_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(556, 381);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(107, 33);
            this.label15.TabIndex = 25;
            this.label15.Text = "Average";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(542, 429);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(153, 33);
            this.label16.TabIndex = 26;
            this.label16.Text = "Letter Grade";
            // 
            // textBox_LetterGrade
            // 
            this.textBox_LetterGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.textBox_LetterGrade.Location = new System.Drawing.Point(716, 435);
            this.textBox_LetterGrade.Name = "textBox_LetterGrade";
            this.textBox_LetterGrade.Size = new System.Drawing.Size(59, 39);
            this.textBox_LetterGrade.TabIndex = 27;
            // 
            // textBox_Average
            // 
            this.textBox_Average.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.textBox_Average.Location = new System.Drawing.Point(716, 381);
            this.textBox_Average.Name = "textBox_Average";
            this.textBox_Average.Size = new System.Drawing.Size(190, 39);
            this.textBox_Average.TabIndex = 28;
            // 
            // textBox_TotalGrade
            // 
            this.textBox_TotalGrade.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.textBox_TotalGrade.Location = new System.Drawing.Point(716, 332);
            this.textBox_TotalGrade.Name = "textBox_TotalGrade";
            this.textBox_TotalGrade.Size = new System.Drawing.Size(190, 39);
            this.textBox_TotalGrade.TabIndex = 29;
            // 
            // textBox_Distinction
            // 
            this.textBox_Distinction.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F);
            this.textBox_Distinction.Location = new System.Drawing.Point(716, 491);
            this.textBox_Distinction.Name = "textBox_Distinction";
            this.textBox_Distinction.Size = new System.Drawing.Size(190, 39);
            this.textBox_Distinction.TabIndex = 30;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.textBox_CourseID);
            this.groupBox1.Controls.Add(this.textBox_CourseName);
            this.groupBox1.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.White;
            this.groupBox1.Location = new System.Drawing.Point(41, 58);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(409, 214);
            this.groupBox1.TabIndex = 31;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Course Unit";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.textBox_Firstname);
            this.groupBox2.Controls.Add(this.textBox_StudentID);
            this.groupBox2.Controls.Add(this.textBox_Lastname);
            this.groupBox2.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.White;
            this.groupBox2.Location = new System.Drawing.Point(41, 278);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(447, 255);
            this.groupBox2.TabIndex = 32;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Student";
            // 
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.groupBox4.Controls.Add(this.label10);
            this.groupBox4.Controls.Add(this.textBox_Grade1);
            this.groupBox4.Controls.Add(this.label11);
            this.groupBox4.Controls.Add(this.textBox_Grade2);
            this.groupBox4.Controls.Add(this.label12);
            this.groupBox4.Controls.Add(this.textBox_Grade3);
            this.groupBox4.Font = new System.Drawing.Font("Arial Narrow", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.ForeColor = System.Drawing.Color.White;
            this.groupBox4.Location = new System.Drawing.Point(552, 58);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(344, 214);
            this.groupBox4.TabIndex = 33;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Grade Input";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(1178, 844);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textBox_Distinction);
            this.Controls.Add(this.textBox_TotalGrade);
            this.Controls.Add(this.textBox_Average);
            this.Controls.Add(this.textBox_LetterGrade);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button_ProcessInput);
            this.Controls.Add(this.button_SaveStudentGrades);
            this.Controls.Add(this.label4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox_CourseID;
        private System.Windows.Forms.TextBox textBox_Grade1;
        private System.Windows.Forms.TextBox textBox_Lastname;
        private System.Windows.Forms.TextBox textBox_Firstname;
        private System.Windows.Forms.TextBox textBox_StudentID;
        private System.Windows.Forms.TextBox textBox_CourseName;
        private System.Windows.Forms.TextBox textBox_Grade3;
        private System.Windows.Forms.TextBox textBox_Grade2;
        private System.Windows.Forms.Button button_SaveStudentGrades;
        private System.Windows.Forms.Button button_ProcessInput;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox textBox_LetterGrade;
        private System.Windows.Forms.TextBox textBox_Average;
        private System.Windows.Forms.TextBox textBox_TotalGrade;
        private System.Windows.Forms.TextBox textBox_Distinction;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox4;
    }
}

