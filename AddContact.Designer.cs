namespace Phone_book
{
    partial class AddContact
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddContact));
            txtAddress = new TextBox();
            txtWork = new TextBox();
            txtMobile = new TextBox();
            txtLName = new TextBox();
            txtFName = new TextBox();
            btnSub = new Button();
            SuspendLayout();
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(37, 257);
            txtAddress.Name = "txtAddress";
            txtAddress.PlaceholderText = "Ex: 12138 Rob Ln, Georgia";
            txtAddress.Size = new Size(187, 23);
            txtAddress.TabIndex = 12;
            // 
            // txtWork
            // 
            txtWork.Location = new Point(37, 199);
            txtWork.Name = "txtWork";
            txtWork.PlaceholderText = "Ex: 5748554758";
            txtWork.Size = new Size(187, 23);
            txtWork.TabIndex = 11;
            // 
            // txtMobile
            // 
            txtMobile.Location = new Point(37, 144);
            txtMobile.Name = "txtMobile";
            txtMobile.PlaceholderText = "Ex: 3627446432";
            txtMobile.Size = new Size(187, 23);
            txtMobile.TabIndex = 10;
            // 
            // txtLName
            // 
            txtLName.Location = new Point(37, 92);
            txtLName.Name = "txtLName";
            txtLName.PlaceholderText = "Ex: Doe";
            txtLName.Size = new Size(187, 23);
            txtLName.TabIndex = 9;
            // 
            // txtFName
            // 
            txtFName.Location = new Point(37, 48);
            txtFName.Name = "txtFName";
            txtFName.PlaceholderText = "Ex: John";
            txtFName.Size = new Size(187, 23);
            txtFName.TabIndex = 8;
            // 
            // btnSub
            // 
            btnSub.Location = new Point(69, 300);
            btnSub.Name = "btnSub";
            btnSub.Size = new Size(101, 23);
            btnSub.TabIndex = 13;
            btnSub.Text = "Submit";
            btnSub.UseVisualStyleBackColor = true;
            btnSub.Click += btnSub_Click;
            // 
            // AddContact
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(252, 359);
            Controls.Add(btnSub);
            Controls.Add(txtAddress);
            Controls.Add(txtWork);
            Controls.Add(txtMobile);
            Controls.Add(txtLName);
            Controls.Add(txtFName);
            Name = "AddContact";
            Text = "AddContact";
            Load += AddContact_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtAddress;
        private TextBox txtWork;
        private TextBox txtMobile;
        private TextBox txtLName;
        private TextBox txtFName;
        private Button btnSub;
    }
}