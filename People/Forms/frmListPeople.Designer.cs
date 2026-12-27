namespace WindowsFormsApp4
{
    partial class frmListPeople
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmListPeople));
            this.label1 = new System.Windows.Forms.Label();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.buAddPerson = new FontAwesome.Sharp.IconButton();
            this.iconPictureBox1 = new FontAwesome.Sharp.IconPictureBox();
            this.buClose = new FontAwesome.Sharp.IconButton();
            this.ctrlPeopleList1 = new WindowsFormsApp4.ctrlPeopleList();
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.label1.Location = new System.Drawing.Point(119, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Mange People";
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "letter-x.png");
            this.imageList1.Images.SetKeyName(1, "add-friend.png");
            // 
            // buAddPerson
            // 
            this.buAddPerson.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buAddPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buAddPerson.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buAddPerson.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.buAddPerson.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.buAddPerson.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.buAddPerson.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.buAddPerson.IconSize = 24;
            this.buAddPerson.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.buAddPerson.Location = new System.Drawing.Point(1005, 52);
            this.buAddPerson.Name = "buAddPerson";
            this.buAddPerson.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.buAddPerson.Size = new System.Drawing.Size(170, 39);
            this.buAddPerson.TabIndex = 6;
            this.buAddPerson.Text = " Add New Person";
            this.buAddPerson.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buAddPerson.UseVisualStyleBackColor = true;
            this.buAddPerson.Click += new System.EventHandler(this.buAddPerson_Click);
            // 
            // iconPictureBox1
            // 
            this.iconPictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.iconPictureBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.iconPictureBox1.IconChar = FontAwesome.Sharp.IconChar.UserGroup;
            this.iconPictureBox1.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.iconPictureBox1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconPictureBox1.IconSize = 88;
            this.iconPictureBox1.Location = new System.Drawing.Point(16, 20);
            this.iconPictureBox1.Name = "iconPictureBox1";
            this.iconPictureBox1.Size = new System.Drawing.Size(97, 88);
            this.iconPictureBox1.TabIndex = 7;
            this.iconPictureBox1.TabStop = false;
            // 
            // buClose
            // 
            this.buClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.buClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buClose.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.buClose.IconChar = FontAwesome.Sharp.IconChar.CircleXmark;
            this.buClose.IconColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(29)))), ((int)(((byte)(46)))));
            this.buClose.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.buClose.Location = new System.Drawing.Point(1118, 451);
            this.buClose.Name = "buClose";
            this.buClose.Size = new System.Drawing.Size(108, 51);
            this.buClose.TabIndex = 8;
            this.buClose.Text = "Close";
            this.buClose.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.buClose.UseVisualStyleBackColor = true;
            this.buClose.Click += new System.EventHandler(this.buClose_Click);
            // 
            // ctrlPeopleList1
            // 
            this.ctrlPeopleList1.BackColor = System.Drawing.Color.Transparent;
            this.ctrlPeopleList1.Location = new System.Drawing.Point(30, 135);
            this.ctrlPeopleList1.Name = "ctrlPeopleList1";
            this.ctrlPeopleList1.Size = new System.Drawing.Size(1185, 295);
            this.ctrlPeopleList1.TabIndex = 5;
            // 
            // People
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1252, 525);
            this.Controls.Add(this.buClose);
            this.Controls.Add(this.iconPictureBox1);
            this.Controls.Add(this.buAddPerson);
            this.Controls.Add(this.ctrlPeopleList1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "People";
            this.Text = "MangePeople";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.iconPictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private ctrlPeopleList ctrlPeopleList1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ImageList imageList1;
        private FontAwesome.Sharp.IconButton buAddPerson;
        private FontAwesome.Sharp.IconPictureBox iconPictureBox1;
        private FontAwesome.Sharp.IconButton buClose;
    }
}

