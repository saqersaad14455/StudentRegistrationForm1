namespace StudentRegistrationForm1
{
    partial class frmRegistratio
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
            lblName = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblGrnder = new Label();
            lbicolor = new Label();
            lblBirthdate = new Label();
            lblCountry = new Label();
            lblResult = new Label();
            txtName = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            grpGender = new GroupBox();
            rdoOther = new RadioButton();
            rdoMale = new RadioButton();
            rdoFemale = new RadioButton();
            lblSelectedColor = new Label();
            dtpBirthdate = new DateTimePicker();
            cmbCountry = new ComboBox();
            btnSubmit = new Button();
            btnReset = new Button();
            btnLode = new Button();
            btnUpload = new Button();
            picStudent = new PictureBox();
            btnPickColor1 = new Button();
            btnSava = new Button();
            grpGender.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(41, 42);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(64, 28);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(41, 98);
            lblEmail.Margin = new Padding(4, 0, 4, 0);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(59, 28);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(41, 154);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.RightToLeft = RightToLeft.Yes;
            lblPassword.Size = new Size(93, 28);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.TopCenter;
            lblPassword.Click += lblPassword_Click;
            // 
            // lblGrnder
            // 
            lblGrnder.AutoSize = true;
            lblGrnder.Location = new Point(41, 210);
            lblGrnder.Margin = new Padding(4, 0, 4, 0);
            lblGrnder.Name = "lblGrnder";
            lblGrnder.Size = new Size(73, 28);
            lblGrnder.TabIndex = 3;
            lblGrnder.Text = "Grnder";
            // 
            // lbicolor
            // 
            lbicolor.AutoSize = true;
            lbicolor.Location = new Point(41, 266);
            lbicolor.Margin = new Padding(4, 0, 4, 0);
            lbicolor.Name = "lbicolor";
            lbicolor.Size = new Size(135, 28);
            lbicolor.TabIndex = 4;
            lbicolor.Text = "Favorite Color";
            lbicolor.Click += label2_Click;
            // 
            // lblBirthdate
            // 
            lblBirthdate.AutoSize = true;
            lblBirthdate.Location = new Point(41, 322);
            lblBirthdate.Margin = new Padding(4, 0, 4, 0);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(92, 28);
            lblBirthdate.TabIndex = 5;
            lblBirthdate.Text = "Birthdate";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Location = new Point(41, 378);
            lblCountry.Margin = new Padding(4, 0, 4, 0);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(139, 28);
            lblCountry.TabIndex = 6;
            lblCountry.Text = "Select Country";
            // 
            // lblResult
            // 
            lblResult.BackColor = Color.White;
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Location = new Point(63, 563);
            lblResult.Margin = new Padding(4, 0, 4, 0);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(500, 50);
            lblResult.TabIndex = 7;
            lblResult.Click += lblResult_Click;
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 34);
            txtName.TabIndex = 8;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 34);
            txtEmail.TabIndex = 9;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(150, 145);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 34);
            txtPassword.TabIndex = 10;
            // 
            // grpGender
            // 
            grpGender.Controls.Add(rdoOther);
            grpGender.Controls.Add(rdoMale);
            grpGender.Controls.Add(rdoFemale);
            grpGender.Location = new Point(150, 190);
            grpGender.Name = "grpGender";
            grpGender.Size = new Size(283, 62);
            grpGender.TabIndex = 11;
            grpGender.TabStop = false;
            grpGender.Text = "Gender";
            // 
            // rdoOther
            // 
            rdoOther.AutoSize = true;
            rdoOther.Location = new Point(195, 28);
            rdoOther.Name = "rdoOther";
            rdoOther.Size = new Size(83, 32);
            rdoOther.TabIndex = 14;
            rdoOther.TabStop = true;
            rdoOther.Text = "Other";
            rdoOther.UseVisualStyleBackColor = true;
            rdoOther.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // rdoMale
            // 
            rdoMale.AutoSize = true;
            rdoMale.Location = new Point(6, 26);
            rdoMale.Name = "rdoMale";
            rdoMale.Size = new Size(76, 32);
            rdoMale.TabIndex = 12;
            rdoMale.TabStop = true;
            rdoMale.Text = "Male";
            rdoMale.UseVisualStyleBackColor = true;
            rdoMale.CheckedChanged += rdoMale_CheckedChanged;
            // 
            // rdoFemale
            // 
            rdoFemale.AutoSize = true;
            rdoFemale.Location = new Point(98, 26);
            rdoFemale.Name = "rdoFemale";
            rdoFemale.Size = new Size(85, 32);
            rdoFemale.TabIndex = 13;
            rdoFemale.TabStop = true;
            rdoFemale.Text = "Femal";
            rdoFemale.UseVisualStyleBackColor = true;
            // 
            // lblSelectedColor
            // 
            lblSelectedColor.AutoSize = true;
            lblSelectedColor.Location = new Point(397, 272);
            lblSelectedColor.Name = "lblSelectedColor";
            lblSelectedColor.Size = new Size(146, 28);
            lblSelectedColor.TabIndex = 14;
            lblSelectedColor.Text = "No Color select";
            // 
            // dtpBirthdate
            // 
            dtpBirthdate.Format = DateTimePickerFormat.Short;
            dtpBirthdate.Location = new Point(183, 322);
            dtpBirthdate.Name = "dtpBirthdate";
            dtpBirthdate.Size = new Size(250, 34);
            dtpBirthdate.TabIndex = 15;
            // 
            // cmbCountry
            // 
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Items.AddRange(new object[] { "", "Yemen ", "Egypt", "Oman", "Jordan" });
            cmbCountry.Location = new Point(182, 378);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(151, 36);
            cmbCountry.TabIndex = 16;
            cmbCountry.SelectedIndexChanged += cmbCountry_SelectedIndexChanged;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(183, 450);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.RightToLeft = RightToLeft.Yes;
            btnSubmit.Size = new Size(100, 35);
            btnSubmit.TabIndex = 17;
            btnSubmit.Text = "Register";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(460, 450);
            btnReset.Name = "btnReset";
            btnReset.RightToLeft = RightToLeft.Yes;
            btnReset.Size = new Size(100, 35);
            btnReset.TabIndex = 18;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnLode
            // 
            btnLode.Location = new Point(460, 509);
            btnLode.Name = "btnLode";
            btnLode.RightToLeft = RightToLeft.Yes;
            btnLode.Size = new Size(137, 35);
            btnLode.TabIndex = 19;
            btnLode.Text = "Load Data";
            btnLode.UseVisualStyleBackColor = true;
            btnLode.Click += btnLode_Click;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(400, 156);
            btnUpload.Name = "btnUpload";
            btnUpload.RightToLeft = RightToLeft.Yes;
            btnUpload.Size = new Size(151, 35);
            btnUpload.TabIndex = 20;
            btnUpload.Text = "Upload Picture";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // picStudent
            // 
            picStudent.BorderStyle = BorderStyle.FixedSingle;
            picStudent.Location = new Point(400, 30);
            picStudent.Name = "picStudent";
            picStudent.Size = new Size(120, 120);
            picStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            picStudent.TabIndex = 21;
            picStudent.TabStop = false;
            // 
            // btnPickColor1
            // 
            btnPickColor1.Location = new Point(183, 258);
            btnPickColor1.Name = "btnPickColor1";
            btnPickColor1.Size = new Size(197, 45);
            btnPickColor1.TabIndex = 22;
            btnPickColor1.Text = "Choose Color";
            btnPickColor1.UseVisualStyleBackColor = true;
            // 
            // btnSava
            // 
            btnSava.Location = new Point(189, 509);
            btnSava.Name = "btnSava";
            btnSava.Size = new Size(107, 35);
            btnSava.TabIndex = 23;
            btnSava.Text = "Save Data";
            btnSava.UseVisualStyleBackColor = true;
            btnSava.Click += btnSava_Click;
            // 
            // frmRegistratio
            // 
            AutoScaleDimensions = new SizeF(11F, 28F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightBlue;
            ClientSize = new Size(800, 634);
            Controls.Add(btnSava);
            Controls.Add(btnPickColor1);
            Controls.Add(picStudent);
            Controls.Add(btnUpload);
            Controls.Add(btnLode);
            Controls.Add(btnReset);
            Controls.Add(btnSubmit);
            Controls.Add(cmbCountry);
            Controls.Add(dtpBirthdate);
            Controls.Add(lblSelectedColor);
            Controls.Add(grpGender);
            Controls.Add(txtPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtName);
            Controls.Add(lblResult);
            Controls.Add(lblCountry);
            Controls.Add(lblBirthdate);
            Controls.Add(lbicolor);
            Controls.Add(lblGrnder);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Font = new Font("Segoe UI", 12F);
            Margin = new Padding(4);
            Name = "frmRegistratio";
            Text = "Student Registration Form";
            Load += Form1_Load;
            grpGender.ResumeLayout(false);
            grpGender.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblGrnder;
        private Label lbicolor;
        private Label lblBirthdate;
        private Label lblCountry;
        private Label lblResult;
        private TextBox txtName;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private GroupBox grpGender;
        private RadioButton rdoMale;
        private RadioButton rdoFemale;
        private RadioButton rdoOther;
        private ColorDialog btnPickCoior;
        private Button btnPickColor;
//private Button btnPickColor;
        private Label lblSelectedColor;
        private DateTimePicker dtpBirthdate;
        private ComboBox cmbCountry;
        private Button btnSubmit;
        private Button btnReset;
        private Button btnLode;
        private Button btnUpload;
        private PictureBox picStudent;
        private Button btnPickColor1;
        private Button btnSava;
    }
}
