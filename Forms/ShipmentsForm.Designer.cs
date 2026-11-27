namespace PostService.WinClient.Forms
{
    partial class ShipmentsForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvShipments = new System.Windows.Forms.DataGridView();
            txtApiUrl    = new System.Windows.Forms.TextBox();
            btnReload    = new System.Windows.Forms.Button();
            btnCreate    = new System.Windows.Forms.Button();
            btnModify    = new System.Windows.Forms.Button();
            btnRemove    = new System.Windows.Forms.Button();
            lblInfo      = new System.Windows.Forms.Label();
            lblTotal     = new System.Windows.Forms.Label();
            lblUrlLabel  = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)dgvShipments).BeginInit();
            SuspendLayout();

            // lblUrlLabel
            lblUrlLabel.AutoSize = true;
            lblUrlLabel.Location = new System.Drawing.Point(12, 18);
            lblUrlLabel.Text = "Адреса API:";
            lblUrlLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            // txtApiUrl
            txtApiUrl.Location = new System.Drawing.Point(100, 15);
            txtApiUrl.Size = new System.Drawing.Size(340, 23);

            // btnReload
            btnReload.Location = new System.Drawing.Point(450, 14);
            btnReload.Size = new System.Drawing.Size(90, 25);
            btnReload.Text = "Оновити";
            btnReload.Click += btnReload_Click;

            // btnCreate
            btnCreate.Location = new System.Drawing.Point(12, 50);
            btnCreate.Size = new System.Drawing.Size(100, 28);
            btnCreate.Text = "Додати";
            btnCreate.Click += btnCreate_Click;

            // btnModify
            btnModify.Location = new System.Drawing.Point(120, 50);
            btnModify.Size = new System.Drawing.Size(100, 28);
            btnModify.Text = "Змінити";
            btnModify.Click += btnModify_Click;

            // btnRemove
            btnRemove.Location = new System.Drawing.Point(228, 50);
            btnRemove.Size = new System.Drawing.Size(100, 28);
            btnRemove.Text = "Видалити";
            btnRemove.Click += btnRemove_Click;

            // dgvShipments
            dgvShipments.Location = new System.Drawing.Point(12, 90);
            dgvShipments.Size = new System.Drawing.Size(760, 340);
            dgvShipments.AllowUserToAddRows = false;
            dgvShipments.AllowUserToDeleteRows = false;
            dgvShipments.ReadOnly = true;
            dgvShipments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvShipments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvShipments.CellDoubleClick += dgvShipments_CellDoubleClick;

            // lblTotal
            lblTotal.AutoSize = true;
            lblTotal.Location = new System.Drawing.Point(12, 440);
            lblTotal.Text = "Записів: 0";

            // lblInfo
            lblInfo.AutoSize = true;
            lblInfo.Location = new System.Drawing.Point(200, 440);
            lblInfo.Text = "";

            // ShipmentsForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(784, 471);
            Controls.Add(lblUrlLabel);
            Controls.Add(txtApiUrl);
            Controls.Add(btnReload);
            Controls.Add(btnCreate);
            Controls.Add(btnModify);
            Controls.Add(btnRemove);
            Controls.Add(dgvShipments);
            Controls.Add(lblTotal);
            Controls.Add(lblInfo);
            Text = "PostService — Облік відправлень";
            Load += ShipmentsForm_Load;

            ((System.ComponentModel.ISupportInitialize)dgvShipments).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.DataGridView dgvShipments;
        private System.Windows.Forms.TextBox txtApiUrl;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnModify;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblUrlLabel;
    }
}
