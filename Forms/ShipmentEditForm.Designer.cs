namespace PostService.WinClient.Forms
{
    partial class ShipmentEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblFormTitle  = new System.Windows.Forms.Label();
            txtSender     = new System.Windows.Forms.TextBox();
            txtRecipient  = new System.Windows.Forms.TextBox();
            txtDesc       = new System.Windows.Forms.TextBox();
            cmbType       = new System.Windows.Forms.ComboBox();
            numWeight     = new System.Windows.Forms.NumericUpDown();
            numDepth      = new System.Windows.Forms.NumericUpDown();
            numWidth      = new System.Windows.Forms.NumericUpDown();
            numHeight     = new System.Windows.Forms.NumericUpDown();
            numDeclVal    = new System.Windows.Forms.NumericUpDown();
            numCost       = new System.Windows.Forms.NumericUpDown();
            btnSave       = new System.Windows.Forms.Button();
            btnCancel     = new System.Windows.Forms.Button();

            var lblSender    = new System.Windows.Forms.Label { Text = "Відправник:", Location = new System.Drawing.Point(15, 50), AutoSize = true };
            var lblRecipient = new System.Windows.Forms.Label { Text = "Одержувач:", Location = new System.Drawing.Point(15, 80), AutoSize = true };
            var lblDesc      = new System.Windows.Forms.Label { Text = "Опис вмісту:", Location = new System.Drawing.Point(15, 110), AutoSize = true };
            var lblType      = new System.Windows.Forms.Label { Text = "Тип доставки:", Location = new System.Drawing.Point(15, 140), AutoSize = true };
            var lblWeight    = new System.Windows.Forms.Label { Text = "Вага (кг):", Location = new System.Drawing.Point(15, 175), AutoSize = true };
            var lblDepth     = new System.Windows.Forms.Label { Text = "Глибина (см):", Location = new System.Drawing.Point(15, 205), AutoSize = true };
            var lblWidth     = new System.Windows.Forms.Label { Text = "Ширина (см):", Location = new System.Drawing.Point(15, 235), AutoSize = true };
            var lblHeight    = new System.Windows.Forms.Label { Text = "Висота (см):", Location = new System.Drawing.Point(15, 265), AutoSize = true };
            var lblDeclVal   = new System.Windows.Forms.Label { Text = "Оцінна вартість:", Location = new System.Drawing.Point(15, 295), AutoSize = true };
            var lblCost      = new System.Windows.Forms.Label { Text = "Ціна доставки:", Location = new System.Drawing.Point(15, 325), AutoSize = true };

            ((System.ComponentModel.ISupportInitialize)numWeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDeclVal).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCost).BeginInit();
            SuspendLayout();

            // lblFormTitle
            lblFormTitle.Location = new System.Drawing.Point(15, 12);
            lblFormTitle.AutoSize = true;
            lblFormTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            // TextBoxes
            txtSender.Location    = new System.Drawing.Point(140, 47);  txtSender.Size    = new System.Drawing.Size(250, 23);
            txtRecipient.Location = new System.Drawing.Point(140, 77);  txtRecipient.Size = new System.Drawing.Size(250, 23);
            txtDesc.Location      = new System.Drawing.Point(140, 107); txtDesc.Size      = new System.Drawing.Size(250, 23);

            // ComboBox
            cmbType.Location      = new System.Drawing.Point(140, 137); cmbType.Size      = new System.Drawing.Size(250, 23);
            cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            // NumericUpDowns
            numWeight.Location  = new System.Drawing.Point(140, 172); numWeight.Size  = new System.Drawing.Size(120, 23); numWeight.DecimalPlaces = 2; numWeight.Maximum = 999;
            numDepth.Location   = new System.Drawing.Point(140, 202); numDepth.Size   = new System.Drawing.Size(120, 23); numDepth.DecimalPlaces = 1; numDepth.Maximum = 999;
            numWidth.Location   = new System.Drawing.Point(140, 232); numWidth.Size   = new System.Drawing.Size(120, 23); numWidth.DecimalPlaces = 1; numWidth.Maximum = 999;
            numHeight.Location  = new System.Drawing.Point(140, 262); numHeight.Size  = new System.Drawing.Size(120, 23); numHeight.DecimalPlaces = 1; numHeight.Maximum = 999;
            numDeclVal.Location = new System.Drawing.Point(140, 292); numDeclVal.Size = new System.Drawing.Size(120, 23); numDeclVal.DecimalPlaces = 2; numDeclVal.Maximum = 99999;
            numCost.Location    = new System.Drawing.Point(140, 322); numCost.Size    = new System.Drawing.Size(120, 23); numCost.DecimalPlaces = 2; numCost.Maximum = 99999;

            // btnSave
            btnSave.Location = new System.Drawing.Point(140, 365);
            btnSave.Size = new System.Drawing.Size(110, 30);
            btnSave.Text = "Зберегти";
            btnSave.Click += btnSave_Click;

            // btnCancel
            btnCancel.Location = new System.Drawing.Point(260, 365);
            btnCancel.Size = new System.Drawing.Size(110, 30);
            btnCancel.Text = "Скасувати";
            btnCancel.Click += btnCancel_Click;

            // ShipmentEditForm
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(420, 415);
            Controls.AddRange(new System.Windows.Forms.Control[] {
                lblFormTitle, lblSender, txtSender, lblRecipient, txtRecipient,
                lblDesc, txtDesc, lblType, cmbType,
                lblWeight, numWeight, lblDepth, numDepth, lblWidth, numWidth,
                lblHeight, numHeight, lblDeclVal, numDeclVal, lblCost, numCost,
                btnSave, btnCancel
            });
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Load += ShipmentEditForm_Load;

            ((System.ComponentModel.ISupportInitialize)numWeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDepth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDeclVal).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCost).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblFormTitle;
        private System.Windows.Forms.TextBox txtSender;
        private System.Windows.Forms.TextBox txtRecipient;
        private System.Windows.Forms.TextBox txtDesc;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.NumericUpDown numWeight;
        private System.Windows.Forms.NumericUpDown numDepth;
        private System.Windows.Forms.NumericUpDown numWidth;
        private System.Windows.Forms.NumericUpDown numHeight;
        private System.Windows.Forms.NumericUpDown numDeclVal;
        private System.Windows.Forms.NumericUpDown numCost;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
