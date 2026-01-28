namespace BasicToDoApp
{
    partial class BasicToDo
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbCreateTask = new GroupBox();
            btnClear = new Button();
            btnAdd = new Button();
            lblTask = new Label();
            lblDueDate = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            groupBox1 = new GroupBox();
            gbCreateTask.SuspendLayout();
            SuspendLayout();
            // 
            // gbCreateTask
            // 
            gbCreateTask.Controls.Add(textBox2);
            gbCreateTask.Controls.Add(textBox1);
            gbCreateTask.Controls.Add(lblDueDate);
            gbCreateTask.Controls.Add(lblTask);
            gbCreateTask.Controls.Add(btnAdd);
            gbCreateTask.Controls.Add(btnClear);
            gbCreateTask.Location = new Point(62, 12);
            gbCreateTask.Name = "gbCreateTask";
            gbCreateTask.Size = new Size(621, 164);
            gbCreateTask.TabIndex = 0;
            gbCreateTask.TabStop = false;
            gbCreateTask.Text = "Create Task";
            // 
            // btnClear
            // 
            btnClear.Location = new Point(345, 114);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 0;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(478, 114);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Location = new Point(78, 33);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(43, 20);
            lblTask.TabIndex = 2;
            lblTask.Text = "Task :";
            // 
            // lblDueDate
            // 
            lblDueDate.AutoSize = true;
            lblDueDate.Location = new Point(42, 77);
            lblDueDate.Name = "lblDueDate";
            lblDueDate.Size = new Size(79, 20);
            lblDueDate.TabIndex = 3;
            lblDueDate.Text = "Due Date :";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(120, 74);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(452, 27);
            textBox1.TabIndex = 4;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(120, 30);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(452, 27);
            textBox2.TabIndex = 5;
            // 
            // groupBox1
            // 
            groupBox1.Location = new Point(62, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(621, 246);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tasks To Complete";
            // 
            // BasicToDo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 626);
            Controls.Add(groupBox1);
            Controls.Add(gbCreateTask);
            Name = "BasicToDo";
            Text = "Basic To Do";
            gbCreateTask.ResumeLayout(false);
            gbCreateTask.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbCreateTask;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label lblDueDate;
        private Label lblTask;
        private Button btnAdd;
        private Button btnClear;
        private GroupBox groupBox1;
    }
}
