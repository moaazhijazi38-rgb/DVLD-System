namespace WindowsFormsApp4
{
    partial class frmAddEditPerson
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditPerson));
            this.labelForm = new System.Windows.Forms.Label();
            this.ctrlAddUpdatePerson1 = new WindowsFormsApp4.ctrlAddUpdatePerson();
            this.SuspendLayout();
            // 
            // labelForm
            // 
            this.labelForm.AutoSize = true;
            this.labelForm.BackColor = System.Drawing.Color.Transparent;
            this.labelForm.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.labelForm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.labelForm.Location = new System.Drawing.Point(349, 34);
            this.labelForm.Name = "labelForm";
            this.labelForm.Size = new System.Drawing.Size(205, 32);
            this.labelForm.TabIndex = 1;
            this.labelForm.Text = "Add New Preson";
            // 
            // ctrlAddUpdatePerson1
            // 
            this.ctrlAddUpdatePerson1.BackColor = System.Drawing.Color.Transparent;
            this.ctrlAddUpdatePerson1.Location = new System.Drawing.Point(32, 85);
            this.ctrlAddUpdatePerson1.Name = "ctrlAddUpdatePerson1";
            this.ctrlAddUpdatePerson1.Size = new System.Drawing.Size(825, 359);
            this.ctrlAddUpdatePerson1.TabIndex = 0;
            this.ctrlAddUpdatePerson1.Load += new System.EventHandler(this.ctrlAddUpdatePerson1_Load);
            // 
            // AddEditPerson_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.ClientSize = new System.Drawing.Size(891, 456);
            this.Controls.Add(this.labelForm);
            this.Controls.Add(this.ctrlAddUpdatePerson1);
            this.Name = "AddEditPerson_Form";
            this.Text = "AddEditPerson_Form";
            this.Load += new System.EventHandler(this.AddEditPerson_Form_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlAddUpdatePerson ctrlAddUpdatePerson1;
        private System.Windows.Forms.Label labelForm;
    }
}