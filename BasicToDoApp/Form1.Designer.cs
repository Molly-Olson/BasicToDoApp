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
            tbTask = new TextBox();
            tbDueDate = new TextBox();
            lblDueDate = new Label();
            lblTask = new Label();
            btnAdd = new Button();
            btnClear = new Button();
            groupBox1 = new GroupBox();
            lbToDo = new ListBox();
            lblClickComplete = new Label();
            gbCreateTask.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // gbCreateTask
            // 
            gbCreateTask.Controls.Add(tbTask);
            gbCreateTask.Controls.Add(tbDueDate);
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
            // tbTask
            // 
            tbTask.Location = new Point(120, 30);
            tbTask.Name = "tbTask";
            tbTask.Size = new Size(452, 27);
            tbTask.TabIndex = 5;
            // 
            // tbDueDate
            // 
            tbDueDate.Location = new Point(120, 74);
            tbDueDate.Name = "tbDueDate";
            tbDueDate.Size = new Size(452, 27);
            tbDueDate.TabIndex = 4;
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
            // lblTask
            // 
            lblTask.AutoSize = true;
            lblTask.Location = new Point(78, 33);
            lblTask.Name = "lblTask";
            lblTask.Size = new Size(43, 20);
            lblTask.TabIndex = 2;
            lblTask.Text = "Task :";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(478, 114);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 1;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(345, 114);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 29);
            btnClear.TabIndex = 0;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lblClickComplete);
            groupBox1.Controls.Add(lbToDo);
            groupBox1.Location = new Point(62, 201);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(621, 246);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tasks To Complete";
            // 
            // lbToDo
            // 
            lbToDo.FormattingEnabled = true;
            lbToDo.Location = new Point(20, 70);
            lbToDo.Name = "lbToDo";
            lbToDo.Size = new Size(577, 144);
            lbToDo.TabIndex = 0;
            // 
            // lblClickComplete
            // 
            lblClickComplete.AutoSize = true;
            lblClickComplete.Location = new Point(224, 38);
            lblClickComplete.Name = "lblClickComplete";
            lblClickComplete.Size = new Size(164, 20);
            lblClickComplete.TabIndex = 1;
            lblClickComplete.Text = "Click to Complete Tasks";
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
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbCreateTask;
        private TextBox tbTask;
        private TextBox tbDueDate;
        private Label lblDueDate;
        private Label lblTask;
        private Button btnAdd;
        private Button btnClear;
        private GroupBox groupBox1;
        private ListBox listBox1;
        private ListBox lbToDo;
        private Label lblClickComplete;
    }
}
