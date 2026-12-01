using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MotorG
{
    public partial class Form3 : Form
    {
        private Motorcycle selectedMotorcycle;
        private readonly PictureBox picMotorcycle = new PictureBox();
        private readonly Button btnChoosePicture = new Button();

        public Form3()
        {
            InitializeComponent();
            btnLogout.Click += (s, e) => Close();
            dgvAdminBikes.SelectionChanged += DgvAdminBikes_SelectionChanged;
            btnUpdate.Click += BtnUpdate_Click;
            btnMarkReturned.Click += BtnMarkReturned_Click;
            ConfigurePictureControls();
            Load += (s, e) =>
            {
                cmbStatus.SelectedIndex = 0;
                RefreshMotorcycles();
            };
        }

        private void RefreshMotorcycles()
        {
            dgvAdminBikes.Rows.Clear();
            foreach (var motorcycle in MotorcycleStore.Motorcycles)
            {
                dgvAdminBikes.Rows.Add(
                    motorcycle.Model,
                    string.Format("₱{0:N2}", motorcycle.DailyRate),
                    motorcycle.Status,
                    motorcycle.Renter,
                    motorcycle.Days);
            }

            if (dgvAdminBikes.Rows.Count > 0)
            {
                dgvAdminBikes.Rows[0].Selected = true;
                DgvAdminBikes_SelectionChanged(null, EventArgs.Empty);
            }
        }

        private void DgvAdminBikes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvAdminBikes.CurrentRow == null || dgvAdminBikes.CurrentRow.Index < 0 ||
                dgvAdminBikes.CurrentRow.Index >= MotorcycleStore.Motorcycles.Count)
            {
                selectedMotorcycle = null;
                lblSelectedBike.Text = "No motorcycle selected";
                return;
            }

            selectedMotorcycle = MotorcycleStore.Motorcycles[dgvAdminBikes.CurrentRow.Index];
            lblSelectedBike.Text = selectedMotorcycle.Model;
            SetMotorcycleImage(selectedMotorcycle.ImagePath);
            numDailyRate.Value = Math.Min(numDailyRate.Maximum,
                Math.Max(numDailyRate.Minimum, selectedMotorcycle.DailyRate));
            cmbStatus.SelectedItem = selectedMotorcycle.Status;
            if (cmbStatus.SelectedIndex < 0)
            {
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void ConfigurePictureControls()
        {
            picMotorcycle.BackColor = Color.FromArgb(244, 246, 249);
            picMotorcycle.BorderStyle = BorderStyle.FixedSingle;
            picMotorcycle.Location = new Point(208, 76);
            picMotorcycle.Name = "picMotorcycle";
            picMotorcycle.Size = new Size(94, 76);
            picMotorcycle.SizeMode = PictureBoxSizeMode.Zoom;
            picMotorcycle.Cursor = Cursors.Hand;
            picMotorcycle.Click += BtnChoosePicture_Click;
            pnlManage.Controls.Add(picMotorcycle);

            btnChoosePicture.BackColor = Color.White;
            btnChoosePicture.FlatStyle = FlatStyle.Flat;
            btnChoosePicture.FlatAppearance.BorderColor = Color.FromArgb(25, 118, 210);
            btnChoosePicture.ForeColor = Color.FromArgb(25, 118, 210);
            btnChoosePicture.Location = new Point(22, 300);
            btnChoosePicture.Size = new Size(280, 26);
            btnChoosePicture.Text = "Choose Motorcycle Picture";
            btnChoosePicture.Cursor = Cursors.Hand;
            btnChoosePicture.Click += BtnChoosePicture_Click;
            pnlManage.Controls.Add(btnChoosePicture);
        }

        private void BtnChoosePicture_Click(object sender, EventArgs e)
        {
            if (selectedMotorcycle == null)
            {
                MessageBox.Show("Select a motorcycle first.", "Picture",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var dialog = new OpenFileDialog())
            {
                dialog.Title = "Choose Motorcycle Picture";
                dialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp|All files|*.*";
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    selectedMotorcycle.ImagePath = dialog.FileName;
                    SetMotorcycleImage(selectedMotorcycle.ImagePath);
                }
            }
        }

        private void SetMotorcycleImage(string imagePath)
        {
            string resolvedPath = ResolveImagePath(imagePath);
            if (string.IsNullOrEmpty(resolvedPath))
            {
                picMotorcycle.Image = null;
                return;
            }

            using (var stream = File.OpenRead(resolvedPath))
            using (var image = Image.FromStream(stream))
            {
                picMotorcycle.Image = new Bitmap(image);
            }
        }

        private string ResolveImagePath(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                return null;
            }

            if (File.Exists(imagePath))
            {
                return imagePath;
            }

            string outputPath = Path.Combine(Application.StartupPath, imagePath);
            return File.Exists(outputPath) ? outputPath : null;
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedMotorcycle == null)
            {
                MessageBox.Show("Select a motorcycle first.", "Update Motorcycle",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            selectedMotorcycle.DailyRate = numDailyRate.Value;
            selectedMotorcycle.Status = cmbStatus.SelectedItem.ToString();
            if (selectedMotorcycle.Status == "Available")
            {
                selectedMotorcycle.Renter = "—";
                selectedMotorcycle.Days = "—";
            }

            int selectedIndex = dgvAdminBikes.CurrentRow.Index;
            RefreshMotorcycles();
            if (selectedIndex < dgvAdminBikes.Rows.Count)
            {
                dgvAdminBikes.ClearSelection();
                dgvAdminBikes.Rows[selectedIndex].Selected = true;
                dgvAdminBikes.CurrentCell = dgvAdminBikes.Rows[selectedIndex].Cells[0];
            }

            MessageBox.Show("Motorcycle updated successfully.", "Update Motorcycle",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnMarkReturned_Click(object sender, EventArgs e)
        {
            if (selectedMotorcycle == null)
            {
                MessageBox.Show("Select a motorcycle first.", "Return Motorcycle",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            selectedMotorcycle.Status = "Available";
            selectedMotorcycle.Renter = "—";
            selectedMotorcycle.Days = "—";
            RefreshMotorcycles();
            MessageBox.Show("Motorcycle marked as returned.", "Return Motorcycle",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
