
namespace BasicProfile
{
    partial class Profile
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
            groupBox1 = new GroupBox();
            BtnCancel = new Button();
            BtnSave = new Button();
            groupBox2 = new GroupBox();
            TxtFileName = new TextBox();
            BirthDate = new DateTimePicker();
            TxtEmail = new TextBox();
            TxtContact = new TextBox();
            TxtAddress = new TextBox();
            TxtBirthPlace = new TextBox();
            TxtAge = new TextBox();
            TxtLastname = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            TxtMiddlename = new TextBox();
            label2 = new Label();
            TxtFirstname = new TextBox();
            label1 = new Label();
            BtnUpload = new Button();
            ProfilePicture = new PictureBox();
            OpenDialog = new OpenFileDialog();
            SaveFileDialog = new SaveFileDialog();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ProfilePicture).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnCancel);
            groupBox1.Controls.Add(BtnSave);
            groupBox1.Dock = DockStyle.Bottom;
            groupBox1.Location = new Point(0, 375);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(451, 63);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "ACTION";
            // 
            // BtnCancel
            // 
            BtnCancel.Location = new Point(286, 22);
            BtnCancel.Name = "BtnCancel";
            BtnCancel.Size = new Size(152, 33);
            BtnCancel.TabIndex = 3;
            BtnCancel.TabStop = false;
            BtnCancel.Text = "&CANCEL";
            BtnCancel.UseVisualStyleBackColor = true;
            BtnCancel.Click += BtnCancel_Click;
            // 
            // BtnSave
            // 
            BtnSave.Location = new Point(11, 22);
            BtnSave.Name = "BtnSave";
            BtnSave.Size = new Size(269, 33);
            BtnSave.TabIndex = 10;
            BtnSave.Text = "&SAVE";
            BtnSave.UseVisualStyleBackColor = true;
            BtnSave.Click += BtnSave_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(TxtFileName);
            groupBox2.Controls.Add(BirthDate);
            groupBox2.Controls.Add(TxtEmail);
            groupBox2.Controls.Add(TxtContact);
            groupBox2.Controls.Add(TxtAddress);
            groupBox2.Controls.Add(TxtBirthPlace);
            groupBox2.Controls.Add(TxtAge);
            groupBox2.Controls.Add(TxtLastname);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(TxtMiddlename);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(TxtFirstname);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(BtnUpload);
            groupBox2.Controls.Add(ProfilePicture);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(451, 375);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "User Information";
            // 
            // TxtFileName
            // 
            TxtFileName.Enabled = false;
            TxtFileName.Font = new Font("Segoe UI", 8F);
            TxtFileName.Location = new Point(31, 119);
            TxtFileName.Name = "TxtFileName";
            TxtFileName.Size = new Size(123, 22);
            TxtFileName.TabIndex = 16;
            TxtFileName.TabStop = false;
            // 
            // BirthDate
            // 
            BirthDate.Location = new Point(286, 138);
            BirthDate.Name = "BirthDate";
            BirthDate.Size = new Size(152, 23);
            BirthDate.TabIndex = 5;
            // 
            // TxtEmail
            // 
            TxtEmail.Location = new Point(84, 335);
            TxtEmail.Name = "TxtEmail";
            TxtEmail.Size = new Size(245, 23);
            TxtEmail.TabIndex = 9;
            // 
            // TxtContact
            // 
            TxtContact.Location = new Point(84, 306);
            TxtContact.Name = "TxtContact";
            TxtContact.RightToLeft = RightToLeft.Yes;
            TxtContact.Size = new Size(162, 23);
            TxtContact.TabIndex = 8;
            TxtContact.Text = "0";
            TxtContact.TextChanged += TxtContact_TextChanged;
            // 
            // TxtAddress
            // 
            TxtAddress.Location = new Point(84, 232);
            TxtAddress.Multiline = true;
            TxtAddress.Name = "TxtAddress";
            TxtAddress.Size = new Size(354, 68);
            TxtAddress.TabIndex = 7;
            // 
            // TxtBirthPlace
            // 
            TxtBirthPlace.Location = new Point(84, 179);
            TxtBirthPlace.Multiline = true;
            TxtBirthPlace.Name = "TxtBirthPlace";
            TxtBirthPlace.Size = new Size(196, 47);
            TxtBirthPlace.TabIndex = 6;
            // 
            // TxtAge
            // 
            TxtAge.Location = new Point(286, 106);
            TxtAge.Name = "TxtAge";
            TxtAge.Size = new Size(68, 23);
            TxtAge.TabIndex = 4;
            TxtAge.Text = "0";
            TxtAge.TextChanged += TxtAge_TextChanged;
            // 
            // TxtLastname
            // 
            TxtLastname.Location = new Point(286, 77);
            TxtLastname.Name = "TxtLastname";
            TxtLastname.Size = new Size(152, 23);
            TxtLastname.TabIndex = 3;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 338);
            label9.Name = "label9";
            label9.Size = new Size(39, 15);
            label9.TabIndex = 15;
            label9.Text = "Email:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(10, 309);
            label8.Name = "label8";
            label8.Size = new Size(52, 15);
            label8.TabIndex = 14;
            label8.Text = "Contact:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 235);
            label7.Name = "label7";
            label7.Size = new Size(52, 15);
            label7.TabIndex = 13;
            label7.Text = "Address:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(198, 138);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 12;
            label6.Text = "Birth Date:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(12, 182);
            label5.Name = "label5";
            label5.Size = new Size(66, 15);
            label5.TabIndex = 11;
            label5.Text = "Birth Place:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(198, 109);
            label4.Name = "label4";
            label4.Size = new Size(31, 15);
            label4.TabIndex = 10;
            label4.Text = "Age:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(198, 80);
            label3.Name = "label3";
            label3.Size = new Size(66, 15);
            label3.TabIndex = 9;
            label3.Text = "Last Name:";
            // 
            // TxtMiddlename
            // 
            TxtMiddlename.Location = new Point(286, 48);
            TxtMiddlename.Name = "TxtMiddlename";
            TxtMiddlename.Size = new Size(152, 23);
            TxtMiddlename.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(198, 51);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 7;
            label2.Text = "Middle Name:";
            // 
            // TxtFirstname
            // 
            TxtFirstname.Location = new Point(286, 19);
            TxtFirstname.Name = "TxtFirstname";
            TxtFirstname.Size = new Size(152, 23);
            TxtFirstname.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(198, 22);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 5;
            label1.Text = "First Name:";
            // 
            // BtnUpload
            // 
            BtnUpload.Location = new Point(12, 147);
            BtnUpload.Name = "BtnUpload";
            BtnUpload.Size = new Size(165, 23);
            BtnUpload.TabIndex = 4;
            BtnUpload.TabStop = false;
            BtnUpload.Text = "&Upload Photo";
            BtnUpload.UseVisualStyleBackColor = true;
            BtnUpload.Click += BtnUpload_Click;
            // 
            // ProfilePicture
            // 
            ProfilePicture.BorderStyle = BorderStyle.FixedSingle;
            ProfilePicture.Location = new Point(31, 22);
            ProfilePicture.Name = "ProfilePicture";
            ProfilePicture.Size = new Size(123, 91);
            ProfilePicture.SizeMode = PictureBoxSizeMode.StretchImage;
            ProfilePicture.TabIndex = 3;
            ProfilePicture.TabStop = false;
            // 
            // OpenDialog
            // 
            OpenDialog.FileName = "openFileDialog1";
            // 
            // Profile
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(451, 438);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            MaximizeBox = false;
            Name = "Profile";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Profile";
            Load += Profile_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)ProfilePicture).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button BtnCancel;
        private Button BtnSave;
        private GroupBox groupBox2;
        private Button BtnUpload;
        private PictureBox ProfilePicture;
        private TextBox TxtMiddlename;
        private Label label2;
        private TextBox TxtFirstname;
        private Label label1;
        private TextBox TxtEmail;
        private TextBox TxtContact;
        private TextBox TxtAddress;
        private TextBox TxtBirthPlace;
        private TextBox TxtAge;
        private TextBox TxtLastname;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private DateTimePicker BirthDate;
        private OpenFileDialog OpenDialog;
        private SaveFileDialog SaveFileDialog;
        private TextBox TxtFileName;
    }
}
