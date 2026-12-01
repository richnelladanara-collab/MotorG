using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MotorG
{
    public partial class Form2 : Form
    {
        private const string AdminUsername = "admin";
        private const string AdminPassword = "admin123";

        public Form2()
        {
            InitializeComponent();
            ConfigureAdminLogo();
            AcceptButton = btnLogin;
            btnLogin.Click += BtnLogin_Click;
            lnkCancel.LinkClicked += (s, e) => DialogResult = DialogResult.Cancel;
            btnTogglePassword.Click += (s, e) =>
            {
                bool hide = txtPassword.PasswordChar == '\0';
                txtPassword.PasswordChar = hide ? '•' : '\0';
                btnTogglePassword.Text = hide ? "SHOW" : "HIDE";
            };
        }

        private void ConfigureAdminLogo()
        {
            string outputLogo = Path.Combine(Application.StartupPath, "logo.png");
            string projectLogo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "..", "..", "..", "logo.png");
            string logoPath = File.Exists(outputLogo) ? outputLogo : projectLogo;

            pnlHeader.BackColor = Color.White;
            pnlHeader.BackgroundImageLayout = ImageLayout.Zoom;
            lblSubtitle.Visible = true;

            if (File.Exists(logoPath))
            {
                using (var stream = File.OpenRead(logoPath))
                using (var image = Image.FromStream(stream))
                {
                    pnlHeader.BackgroundImage = new Bitmap(image);
                }
            }
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == AdminUsername && txtPassword.Text == AdminPassword)
            {
                DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Incorrect username or password.", "Login failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}