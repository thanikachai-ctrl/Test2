using System;
using System.Drawing;
using System.Windows.Forms;

namespace aha
{
    public partial class Form1 : Form
    {
        // Controls
        private GroupBox gbEntry;
        private GroupBox gbReceipt;
        private GroupBox gbItems;

        private Label lblBrand, lblType, lblModel, lblColor, lblSerial, lblProblem, lblPhone;
        private TextBox txtBrand, txtModel, txtColor, txtSerial, txtProblem, txtPhone;
        private ComboBox cmbType;
        private Button btnAdd;

        private Label lblRCode, lblRBrand, lblRType, lblRModel, lblRColor, lblRSerial, lblRProblem, lblRPhone, lblPrice;
        private TextBox txtRCode, txtRBrand, txtRType, txtRModel, txtRColor, txtRSerial, txtRProblem, txtRPhone;
        private TextBox txtPrice;
        private Button btnCalculate, btnDelete;

        private DataGridView dgvItems;
        private PictureBox pbLogo;

        private int nextId = 1;

        public Form1()
        {
            InitializeCustomComponent();
        }

        private void InitializeCustomComponent()
        {
            // Form
            this.Text = "Computer Repair - Item Entry & Receipt";
            this.ClientSize = new Size(1100, 700);
            this.BackColor = Color.FromArgb(245, 248, 250);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            // GroupBoxes
            gbEntry = new GroupBox() { Text = "Record Item", Dock = DockStyle.Left, Width = 360, Padding = new Padding(10) };
            gbReceipt = new GroupBox() { Text = "Receipt / Print", Dock = DockStyle.Right, Width = 360, Padding = new Padding(10) };
            gbItems = new GroupBox() { Text = "Saved Items", Dock = DockStyle.Fill, Padding = new Padding(10) };

            gbEntry.Font = new Font(this.Font.FontFamily, 10F, FontStyle.Regular);
            gbReceipt.Font = new Font(this.Font.FontFamily, 10F, FontStyle.Regular);
            gbItems.Font = new Font(this.Font.FontFamily, 10F, FontStyle.Regular);

            // Left - Entry controls
            int leftX = 12, leftY = 24, labelW = 110, ctrlW = 200, spacingY = 36;

            lblBrand = new Label() { Text = "Brand:", Location = new Point(leftX, leftY), Width = labelW };
            txtBrand = new TextBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW };

            leftY += spacingY;
            lblType = new Label() { Text = "Type:", Location = new Point(leftX, leftY), Width = labelW };
            cmbType = new ComboBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Desktop", "Laptop", "All-in-One", "Server", "Other" });
            cmbType.SelectedIndex = 0;

            leftY += spacingY;
            lblModel = new Label() { Text = "Model:", Location = new Point(leftX, leftY), Width = labelW };
            txtModel = new TextBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW };

            leftY += spacingY;
            lblColor = new Label() { Text = "Color:", Location = new Point(leftX, leftY), Width = labelW };
            txtColor = new TextBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW };

            leftY += spacingY;
            lblSerial = new Label() { Text = "Serial No.:", Location = new Point(leftX, leftY), Width = labelW };
            txtSerial = new TextBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW };

            leftY += spacingY;
            lblProblem = new Label() { Text = "Problem:", Location = new Point(leftX, leftY), Width = labelW };
            txtProblem = new TextBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW };

            leftY += spacingY;
            lblPhone = new Label() { Text = "Customer Phone:", Location = new Point(leftX, leftY), Width = labelW };
            txtPhone = new TextBox() { Location = new Point(leftX + labelW, leftY - 3), Width = ctrlW };

            leftY += spacingY + 10;
            btnAdd = new Button() { Text = "Add Item", Location = new Point(leftX + labelW, leftY), Width = 120, Height = 34, BackColor = Color.FromArgb(0, 120, 215), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += BtnAdd_Click;

            // Add entry controls to gbEntry
            gbEntry.Controls.AddRange(new Control[] {
                lblBrand, txtBrand,
                lblType, cmbType,
                lblModel, txtModel,
                lblColor, txtColor,
                lblSerial, txtSerial,
                lblProblem, txtProblem,
                lblPhone, txtPhone,
                btnAdd
            });

            // Right - Receipt controls
            int rx = 12, ry = 24, rLabelW = 100, rCtrlW = 220, rspY = 36;

            lblRCode = new Label() { Text = "Item Code:", Location = new Point(rx, ry), Width = rLabelW };
            txtRCode = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW };

            ry += rspY;
            lblRBrand = new Label() { Text = "Brand:", Location = new Point(rx, ry), Width = rLabelW };
            txtRBrand = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblRType = new Label() { Text = "Type:", Location = new Point(rx, ry), Width = rLabelW };
            txtRType = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblRModel = new Label() { Text = "Model:", Location = new Point(rx, ry), Width = rLabelW };
            txtRModel = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblRColor = new Label() { Text = "Color:", Location = new Point(rx, ry), Width = rLabelW };
            txtRColor = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblRSerial = new Label() { Text = "Serial No.:", Location = new Point(rx, ry), Width = rLabelW };
            txtRSerial = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblRProblem = new Label() { Text = "Problem:", Location = new Point(rx, ry), Width = rLabelW };
            txtRProblem = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblRPhone = new Label() { Text = "Phone:", Location = new Point(rx, ry), Width = rLabelW };
            txtRPhone = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW, Enabled = false };

            ry += rspY;
            lblPrice = new Label() { Text = "Repair Price:", Location = new Point(rx, ry), Width = rLabelW };
            txtPrice = new TextBox() { Location = new Point(rx + rLabelW, ry - 3), Width = rCtrlW };

            ry += rspY + 10;
            btnCalculate = new Button() { Text = "Calculate / Print", Location = new Point(rx + rLabelW, ry), Width = 140, Height = 36, BackColor = Color.FromArgb(34, 177, 76), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnCalculate.FlatAppearance.BorderSize = 0;
            btnCalculate.Click += BtnCalculate_Click;

            btnDelete = new Button() { Text = "Delete Item", Location = new Point(rx + rLabelW + 150, ry), Width = 110, Height = 36, BackColor = Color.FromArgb(231, 76, 60), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.Click += BtnDelete_Click;

            // Add receipt controls to gbReceipt
            gbReceipt.Controls.AddRange(new Control[] {
                lblRCode, txtRCode,
                lblRBrand, txtRBrand,
                lblRType, txtRType,
                lblRModel, txtRModel,
                lblRColor, txtRColor,
                lblRSerial, txtRSerial,
                lblRProblem, txtRProblem,
                lblRPhone, txtRPhone,
                lblPrice, txtPrice,
                btnCalculate, btnDelete
            });

            // Bottom - DataGridView and logo
            dgvItems = new DataGridView()
            {
                Dock = DockStyle.Top,
                Height = 380,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            dgvItems.Columns.Add("Code", "Code");
            dgvItems.Columns.Add("Brand", "Brand");
            dgvItems.Columns.Add("Type", "Type");
            dgvItems.Columns.Add("Model", "Model");
            dgvItems.Columns.Add("Color", "Color");
            dgvItems.Columns.Add("Serial", "Serial No.");
            dgvItems.Columns.Add("Problem", "Problem");
            dgvItems.Columns.Add("Phone", "Phone");
            dgvItems.Columns.Add("Price", "Price");

            dgvItems.RowHeaderMouseClick += DgvItems_RowHeaderMouseClick;
            // support keyboard navigation selection
            dgvItems.SelectionChanged += DgvItems_SelectionChanged;

            // Logo
            pbLogo = new PictureBox()
            {
                Dock = DockStyle.Bottom,
                Height = 100,
                BackColor = Color.Transparent,
                SizeMode = PictureBoxSizeMode.Zoom
            };
            // Draw a placeholder logo in Paint event to maintain aspect ratio and avoid external image dependency.
            pbLogo.Paint += (s, e) =>
            {
                e.Graphics.Clear(Color.White);
                using (Brush b = new SolidBrush(Color.FromArgb(0, 120, 215)))
                using (Font f = new Font("Segoe UI", 20F, FontStyle.Bold))
                {
                    SizeF sz = e.Graphics.MeasureString("My Repair Shop", f);
                    float x = (pbLogo.Width - sz.Width) / 2;
                    float y = (pbLogo.Height - sz.Height) / 2;
                    e.Graphics.DrawString("My Repair Shop", f, b, x, y);
                }
            };

            gbItems.Controls.AddRange(new Control[] { dgvItems, pbLogo });

            // Add groupboxes to form
            this.Controls.AddRange(new Control[] { gbItems, gbReceipt, gbEntry });

            // Small UX touches
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        // Add item: read left-side inputs, add to DataGridView
        private void BtnAdd_Click(object sender, EventArgs e)
        {
            // Basic validation for required fields: brand and phone and serial
            if (string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Please enter Brand.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBrand.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter Customer Phone.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            string code = $"ITM{nextId:D4}";
            nextId++;

            dgvItems.Rows.Add(new object[] {
                code,
                txtBrand.Text.Trim(),
                cmbType.Text,
                txtModel.Text.Trim(),
                txtColor.Text.Trim(),
                txtSerial.Text.Trim(),
                txtProblem.Text.Trim(),
                txtPhone.Text.Trim(),
                "" // price initially empty
            });

            ClearEntryFields();
        }

        private void ClearEntryFields()
        {
            txtBrand.Clear();
            cmbType.SelectedIndex = 0;
            txtModel.Clear();
            txtColor.Clear();
            txtSerial.Clear();
            txtProblem.Clear();
            txtPhone.Clear();
            txtBrand.Focus();
        }

        // When a row is selected, populate receipt fields
        private void DgvItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count == 0) return;
            var r = dgvItems.SelectedRows[0];
            PopulateReceiptFromRow(r);
        }

        // Also support clicking row header
        private void DgvItems_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvItems.Rows[e.RowIndex];
            PopulateReceiptFromRow(r);
        }

        private void PopulateReceiptFromRow(DataGridViewRow row)
        {
            if (row == null) return;
            txtRCode.Text = row.Cells["Code"].Value?.ToString();
            txtRBrand.Text = row.Cells["Brand"].Value?.ToString();
            txtRType.Text = row.Cells["Type"].Value?.ToString();
            txtRModel.Text = row.Cells["Model"].Value?.ToString();
            txtRColor.Text = row.Cells["Color"].Value?.ToString();
            txtRSerial.Text = row.Cells["Serial"].Value?.ToString();
            txtRProblem.Text = row.Cells["Problem"].Value?.ToString();
            txtRPhone.Text = row.Cells["Phone"].Value?.ToString();
            txtPrice.Text = row.Cells["Price"].Value?.ToString();

            // Per requirement: only code and price are editable on receipt side.
            txtRCode.Enabled = true;
            txtPrice.Enabled = true;

            txtRBrand.Enabled = false;
            txtRType.Enabled = false;
            txtRModel.Enabled = false;
            txtRColor.Enabled = false;
            txtRSerial.Enabled = false;
            txtRProblem.Enabled = false;
            txtRPhone.Enabled = false;
        }

        // Calculate/Print: update price in grid (if matching code), then show receipt preview
        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRCode.Text))
            {
                MessageBox.Show("Enter or select an Item Code.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Find row by Code
            DataGridViewRow found = null;
            foreach (DataGridViewRow r in dgvItems.Rows)
            {
                if (string.Equals((r.Cells["Code"].Value ?? "").ToString(), txtRCode.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    found = r;
                    break;
                }
            }

            if (found == null)
            {
                MessageBox.Show("Item Code not found in saved items.", "Not found", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Validate price
            decimal priceVal = 0m;
            if (!string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                if (!decimal.TryParse(txtPrice.Text.Trim(), out priceVal) || priceVal < 0)
                {
                    MessageBox.Show("Enter a valid non-negative price.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPrice.Focus();
                    return;
                }
            }

            // Update grid
            found.Cells["Price"].Value = priceVal == 0 ? "" : priceVal.ToString("F2");

            // Build receipt text
            string receipt = $"--- Receipt ---\r\n"
                + $"Code: {found.Cells["Code"].Value}\r\n"
                + $"Brand: {found.Cells["Brand"].Value}\r\n"
                + $"Type: {found.Cells["Type"].Value}\r\n"
                + $"Model: {found.Cells["Model"].Value}\r\n"
                + $"Color: {found.Cells["Color"].Value}\r\n"
                + $"Serial: {found.Cells["Serial"].Value}\r\n"
                + $"Problem: {found.Cells["Problem"].Value}\r\n"
                + $"Phone: {found.Cells["Phone"].Value}\r\n"
                + $"Price: {(priceVal > 0 ? priceVal.ToString("C2") : "-")}\r\n"
                + $"----------------\r\n"
                + $"Printed: {DateTime.Now}";

            MessageBox.Show(receipt, "Receipt Preview", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Delete item by selected row or code
        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvItems.SelectedRows.Count > 0)
            {
                var r = dgvItems.SelectedRows[0];
                if (MessageBox.Show($"Delete item {r.Cells["Code"].Value}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    dgvItems.Rows.Remove(r);
                    ClearReceiptFields();
                }
                return;
            }

            // If no selection, try by code
            if (!string.IsNullOrWhiteSpace(txtRCode.Text))
            {
                DataGridViewRow found = null;
                foreach (DataGridViewRow r in dgvItems.Rows)
                {
                    if (string.Equals((r.Cells["Code"].Value ?? "").ToString(), txtRCode.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        found = r;
                        break;
                    }
                }
                if (found != null)
                {
                    if (MessageBox.Show($"Delete item {found.Cells["Code"].Value}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        dgvItems.Rows.Remove(found);
                        ClearReceiptFields();
                    }
                    return;
                }
            }

            MessageBox.Show("No item selected or matching code found to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ClearReceiptFields()
        {
            txtRCode.Clear();
            txtRBrand.Clear();
            txtRType.Clear();
            txtRModel.Clear();
            txtRColor.Clear();
            txtRSerial.Clear();
            txtRProblem.Clear();
            txtRPhone.Clear();
            txtPrice.Clear();
        }
    }
}
