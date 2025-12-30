using BasicProfile.Entity;
using BasicProfile.GeneratedId;
using BasicProfile.Repository;

namespace BasicProfile
{
    public partial class Profile : Form
    {
        DbPerson dbPerson;

        public Profile()
        {
            InitializeComponent();

            dbPerson = new DbPerson();
            dbPerson.retrieveId = new GenerateId();
        }

        private async void BtnUpload_Click(object sender, EventArgs e)
        {
            OpenDialog.Title = "Open Image";
            OpenDialog.Filter = "Image Files(*.JPG;*.GIF;*.PNG)|*.JPG;*.GIF;*.PNG|All files (*.*)|*.*";
            OpenDialog.InitialDirectory = @"C:\";

            if (OpenDialog.ShowDialog() == DialogResult.OK)
            {
                string filename = OpenDialog.FileName;
                TxtFileName.Text = filename;
                ProfilePicture.Load(filename);
                MessageBox.Show("Photo Uploaded Successfully");
            }
            OpenDialog.Dispose();
            TxtFirstname.Focus();
        }

        //TEXT CHANGE EVENTS
        #region
        private void TxtAge_TextChanged(object sender, EventArgs e)
        {
            if (!short.TryParse(TxtAge.Text, out short age))
            {
                if (string.IsNullOrEmpty(TxtAge.Text))
                    return;

                TxtAge.Text = "0";
                MessageBox.Show("Enter your age", "NUMBER ONLY");
            }
        }

        private void TxtContact_TextChanged(object sender, EventArgs e)
        {
            if (TxtContact.TextLength > 11)
            {
                MessageBox.Show("Enter your contact number");
                TxtContact.Text = TxtContact.Text.Remove(TxtContact.Text.Length - 1);
            }
            else if (!decimal.TryParse(TxtContact.Text, out decimal contact))
            {
                if (string.IsNullOrEmpty(TxtContact.Text))
                    return;
                MessageBox.Show("Enter number only");
                TxtContact.Text = "0";
            }
        }
        #endregion

        private async void BtnSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog.Title = "Open Image";
            SaveFileDialog.Filter = "Image Files(*.JPG;*.GIF;*.PNG)|*.JPG;*.GIF;*.PNG|All files (*.*)|*.*";
            SaveFileDialog.InitialDirectory = @"C:\";

            if (ProfilePicture.Image == null)
                MessageBox.Show("Upload your profile picture", "Profile Picture \"Required!\"");
            else if (MessageBox.Show("Save Profile Information?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                byte[] profile = File.ReadAllBytes(TxtFileName.Text);

                await dbPerson.Insert(new Person()
                {
                    PersonId = await dbPerson.retrieveId.GetId(),
                    FirstName = TxtFirstname.Text,
                    MiddleName = TxtMiddlename.Text,
                    LastName = TxtLastname.Text,
                    Age = Convert.ToByte(TxtAge.Text),
                    BirthPlace = TxtBirthPlace.Text,
                    BirthDate = BirthDate.Value,
                    Address = TxtAddress.Text,
                    Contact = TxtContact.Text,
                    Email = TxtEmail.Text,
                    Photo = profile
                });

                MessageBox.Show("Successfully Saved", "SAVED");
            }
            SaveFileDialog.Dispose();
        }

        private async void BtnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Do you want to exit?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                Application.Exit();
        }

        private async void Profile_Load(object sender, EventArgs e)
        {
            TxtFirstname.Focus();
        }
    }
}
