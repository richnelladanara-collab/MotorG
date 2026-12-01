using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace MotorG
{
    public partial class Form1 : Form
    {
        private Motorcycle selectedMotorcycle;

        public Form1()
        {
            InitializeComponent();
            btnAdminLogin.Click += BtnAdminLogin_Click;
            dgvMotorcycles.SelectionChanged += DgvMotorcycles_SelectionChanged;
            numDays.ValueChanged += NumDays_ValueChanged;
            btnRentNow.Click += BtnRentNow_Click;
            pnlGrid.Resize += (s, e) => LayoutMotorcyclePanel();
            LayoutMotorcyclePanel();
            Load += (s, e) => RefreshMotorcycles();
        }

        private void LayoutMotorcyclePanel()
        {
            const int top = 78;
            const int bottom = 20;
            const int gap = 12;
            const int minimumPictureWidth = 220;
            const int minimumListWidth = 300;

            int availableWidth = pnlGrid.ClientSize.Width - 40;
            int pictureWidth = Math.Max(minimumPictureWidth,
                (int)(availableWidth * 0.38));
            int listWidth = availableWidth - pictureWidth - gap;

            if (listWidth < minimumListWidth)
            {
                listWidth = minimumListWidth;
                pictureWidth = Math.Max(minimumPictureWidth,
                    availableWidth - listWidth - gap);
            }

            int height = Math.Max(100, pnlGrid.ClientSize.Height - top - bottom);
            picMotorcycle.Location = new System.Drawing.Point(20, top);
            picMotorcycle.Size = new System.Drawing.Size(pictureWidth, height);
            dgvMotorcycles.Location = new System.Drawing.Point(
                picMotorcycle.Right + gap, top);
            dgvMotorcycles.Size = new System.Drawing.Size(listWidth, height);
        }

        private void RefreshMotorcycles()
        {
            dgvMotorcycles.Rows.Clear();
            foreach (var motorcycle in MotorcycleStore.Motorcycles)
            {
                dgvMotorcycles.Rows.Add(
                    motorcycle.Model,
                    string.Format("₱{0:N2}", motorcycle.DailyRate),
                    motorcycle.Status);
            }

            if (dgvMotorcycles.Rows.Count > 0)
            {
                dgvMotorcycles.Rows[0].Selected = true;
                DgvMotorcycles_SelectionChanged(null, EventArgs.Empty);
            }
        }

        private void DgvMotorcycles_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvMotorcycles.CurrentRow == null || dgvMotorcycles.CurrentRow.Index < 0 ||
                dgvMotorcycles.CurrentRow.Index >= MotorcycleStore.Motorcycles.Count)
            {
                selectedMotorcycle = null;
                lblSelectedBike.Text = "None selected";
                SetMotorcycleImage(null);
                UpdateTotalEstimate();
                return;
            }

            selectedMotorcycle = MotorcycleStore.Motorcycles[dgvMotorcycles.CurrentRow.Index];
            lblSelectedBike.Text = selectedMotorcycle.Model;
            SetMotorcycleImage(selectedMotorcycle.ImagePath);
            UpdateTotalEstimate();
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

        private void NumDays_ValueChanged(object sender, EventArgs e)
        {
            UpdateTotalEstimate();
        }

        private void UpdateTotalEstimate()
        {
            decimal total = selectedMotorcycle == null
                ? 0m
                : selectedMotorcycle.DailyRate * numDays.Value;
            lblTotalEstimate.Text = string.Format("Estimated Total: ₱{0:N2}", total);
        }

        private void BtnRentNow_Click(object sender, EventArgs e)
        {
            if (selectedMotorcycle == null)
            {
                MessageBox.Show("Select a motorcycle first.", "Rental", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            string customerName = txtCustomerName.Text.Trim();
            if (customerName.Length == 0)
            {
                MessageBox.Show("Enter your full name.", "Rental", MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                txtCustomerName.Focus();
                return;
            }

            if (selectedMotorcycle.Status != "Available")
            {
                MessageBox.Show("This motorcycle is not currently available.", "Rental",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int days = (int)numDays.Value;
            decimal total = selectedMotorcycle.DailyRate * days;
            selectedMotorcycle.Status = "Rented";
            selectedMotorcycle.Renter = customerName;
            selectedMotorcycle.Days = days.ToString();

            string receipt = string.Format(
                "RENTAL RECEIPT\r\n\r\nCustomer: {0}\r\nMotorcycle: {1}\r\nDaily Rate: ₱{2:N2}\r\nRental Days: {3}\r\nTotal Amount: ₱{4:N2}\r\nDate: {5:g}",
                customerName,
                selectedMotorcycle.Model,
                selectedMotorcycle.DailyRate,
                days,
                total,
                DateTime.Now);

            lblReceipt.Text = receipt;
            RefreshMotorcycles();
            MessageBox.Show(receipt, "Rental Receipt", MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnAdminLogin_Click(object sender, EventArgs e)
        {
            using (var login = new Form2())
            {
                if (login.ShowDialog(this) == DialogResult.OK)
                {
                    Hide();
                    using (var dashboard = new Form3())
                    {
                        dashboard.ShowDialog();
                    }
                    RefreshMotorcycles();
                    Show();
                }
            }
        }
    }
}