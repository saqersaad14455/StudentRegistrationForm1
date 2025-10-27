using System.Text.RegularExpressions; // أعلى الملف




namespace StudentRegistrationForm1
{
    public partial class frmRegistratio : Form
    {
        public frmRegistratio()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void rdoMale_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void cmbCountry_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbCountry.Items.Add("Yemen");
            cmbCountry.Items.Add("Egypt");
            cmbCountry.Items.Add("Oman");
            cmbCountry.Items.Add("Jordan");


        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {

        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // Validate Name
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            // Basic Email check
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Enter a valid email address!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmail.Focus();
                return;
            }

            // Password length
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Focus();
                return;
            }

            // Gender
            if (!rdoMale.Checked && !rdoFemale.Checked && !rdoOther.Checked)
            {
                MessageBox.Show("Please select a gender!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Country
            if (cmbCountry.SelectedItem == null)
            {
                MessageBox.Show("Please select a country!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCountry.Focus();
                return;
            }

            // Color
            if (lblSelectedColor.Text == "No Color Selected")
            {
                MessageBox.Show("Please select your favorite color!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // If passed → display data (نفس الكود للعرض)
            string name = txtName.Text;
            string email = txtEmail.Text;
            string gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other";
            string birthdate = dtpBirthdate.Value.ToShortDateString();
            string country = cmbCountry.SelectedItem.ToString();
            string color = lblSelectedColor.Text.Replace("Selected Color: ", "");

            lblResult.Text = $"Name: {name}\nEmail: {email}\nGender: {gender}\n" +
                             $"Birthdate: {birthdate}\nCountry: {country}\nFavorite Color: {color}";



        }






        private void lblPassword_Click(object sender, EventArgs e)
        {

        }

        private void btnPickColor_Click_1(object sender, EventArgs e)
        {

            ColorDialog colorDialog = new ColorDialog();
            if (colorDialog.ShowDialog() == DialogResult.OK)
            {
                lblSelectedColor.Text = $"Selected Color: {colorDialog.Color.Name}";
            }

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";

            rdoMale.Checked = false;
            rdoFemale.Checked = false;
            rdoOther.Checked = false;

            cmbCountry.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Now;

            lblSelectedColor.Text = "No Color Selected";
            lblResult.Text = "";

            picStudent.Image = null;

            txtName.Focus();


        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);
            }


        }

        private void btnSava_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email before saving!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string data = $"{txtName.Text}\n" +
                          $"{txtEmail.Text}\n" +
                          $"{txtPassword.Text}\n" +
                          $"{(rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other")}\n" +
                          $"{dtpBirthdate.Value.ToShortDateString()}\n" +
                          $"{cmbCountry.SelectedItem?.ToString()}\n" +
                          $"{lblSelectedColor.Text.Replace("Selected Color: ", "")}\n" +
                          $"{(picStudent.Image != null ? "student_picture.jpg" : "NoImage")}\n";

            File.WriteAllText("student_data.txt", data);

            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");
            }

            MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);


        }

        private void btnLode_Click(object sender, EventArgs e)
        {

            if (!File.Exists("student_data.txt"))
            {
                MessageBox.Show("No saved data found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] lines = File.ReadAllLines("student_data.txt");
            if (lines.Length < 8)
            {
                MessageBox.Show("Saved data is incomplete or corrupted!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtName.Text = lines[0];
            txtEmail.Text = lines[1];
            txtPassword.Text = lines[2];

            if (lines[3] == "Male") rdoMale.Checked = true;
            else if (lines[3] == "Female") rdoFemale.Checked = true;
            else rdoOther.Checked = true;

            dtpBirthdate.Value = DateTime.Parse(lines[4]);
            cmbCountry.SelectedItem = lines[5];
            lblSelectedColor.Text = "Selected Color: " + lines[6];

            if (File.Exists("student_picture.jpg") && lines[7] == "student_picture.jpg")
            {
                picStudent.Image = Image.FromFile("student_picture.jpg");
            }
            else
            {
                picStudent.Image = null;
            }

            MessageBox.Show("Data loaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}
