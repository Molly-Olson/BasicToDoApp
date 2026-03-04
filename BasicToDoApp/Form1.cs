namespace BasicToDoApp
{
    public partial class BasicToDo : Form
    {
        public BasicToDo()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            tbTask.Text = "";
            tbDueDate.Text = "";
        }
       
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (tbDueDate.Text.Length <= 0)
            {
                MessageBox.Show("Date Field can not be empty.");
                return;
            }

            DateOnly parsedDate;

            if (DateOnly.TryParse(tbDueDate.Text, out parsedDate) == false)
            {
                // date was a bad format
                MessageBox.Show("Date format should be YYYY-MM-DD");
                return;
            }

            var newTodo = new ToDo { Text = tbTask.Text, Date = parsedDate };
            lbToDo.Items.Add(newTodo);

            tbTask.Text = "";
            tbDueDate.Text = "";
        }
    }
}
