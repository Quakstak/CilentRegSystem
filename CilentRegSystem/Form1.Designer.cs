namespace CilentRegSystem
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.clientBindingNavigator = new System.Windows.Forms.BindingNavigator(this.components);
            this.clientBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.bindingNavigatorCountItem = new System.Windows.Forms.ToolStripLabel();
            this.bindingNavigatorDeleteItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveFirstItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMovePreviousItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorPositionItem = new System.Windows.Forms.ToolStripTextBox();
            this.bindingNavigatorSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.bindingNavigatorMoveNextItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorMoveLastItem = new System.Windows.Forms.ToolStripButton();
            this.bindingNavigatorSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.clientBindingNavigatorSaveItem = new System.Windows.Forms.ToolStripButton();
            this.addBtn = new System.Windows.Forms.Button();
            this.fNameLbl = new System.Windows.Forms.Label();
            this.fNameTBox = new System.Windows.Forms.TextBox();
            this.lNameLbl = new System.Windows.Forms.Label();
            this.addressLbl = new System.Windows.Forms.Label();
            this.phoneNumLbl = new System.Windows.Forms.Label();
            this.emailLbl = new System.Windows.Forms.Label();
            this.lNameTBox = new System.Windows.Forms.TextBox();
            this.addressTBox = new System.Windows.Forms.TextBox();
            this.pNumTBox = new System.Windows.Forms.TextBox();
            this.emailTBox = new System.Windows.Forms.TextBox();
            this.FilePath = new System.Windows.Forms.Label();
            this.ClientDataDisplay = new System.Windows.Forms.DataGridView();
            this.editBtn = new System.Windows.Forms.Button();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.addGroupBox = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.pCategoryComboBox = new System.Windows.Forms.ComboBox();
            this.editGroupBox = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pCategoryEditComboBox = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.idEditTBox = new System.Windows.Forms.TextBox();
            this.IDEditLbl = new System.Windows.Forms.Label();
            this.fNameEditTBox = new System.Windows.Forms.TextBox();
            this.closeEditBtn = new System.Windows.Forms.Button();
            this.editEditButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.emailEditTBox = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.pNumEditTBox = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.addressEditTBox = new System.Windows.Forms.TextBox();
            this.lNameEditTBox = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.importButton = new System.Windows.Forms.Button();
            this.exportButton = new System.Windows.Forms.Button();
            this.exportFileType = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.clientBindingNavigator)).BeginInit();
            this.clientBindingNavigator.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clientBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClientDataDisplay)).BeginInit();
            this.addGroupBox.SuspendLayout();
            this.editGroupBox.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // clientBindingNavigator
            // 
            this.clientBindingNavigator.AddNewItem = null;
            this.clientBindingNavigator.BindingSource = this.clientBindingSource;
            this.clientBindingNavigator.CountItem = this.bindingNavigatorCountItem;
            this.clientBindingNavigator.DeleteItem = this.bindingNavigatorDeleteItem;
            this.clientBindingNavigator.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.clientBindingNavigator.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bindingNavigatorMoveFirstItem,
            this.bindingNavigatorMovePreviousItem,
            this.bindingNavigatorSeparator,
            this.bindingNavigatorPositionItem,
            this.bindingNavigatorCountItem,
            this.bindingNavigatorSeparator1,
            this.bindingNavigatorMoveNextItem,
            this.bindingNavigatorMoveLastItem,
            this.bindingNavigatorSeparator2,
            this.bindingNavigatorDeleteItem,
            this.clientBindingNavigatorSaveItem});
            this.clientBindingNavigator.Location = new System.Drawing.Point(0, 0);
            this.clientBindingNavigator.MoveFirstItem = this.bindingNavigatorMoveFirstItem;
            this.clientBindingNavigator.MoveLastItem = this.bindingNavigatorMoveLastItem;
            this.clientBindingNavigator.MoveNextItem = this.bindingNavigatorMoveNextItem;
            this.clientBindingNavigator.MovePreviousItem = this.bindingNavigatorMovePreviousItem;
            this.clientBindingNavigator.Name = "clientBindingNavigator";
            this.clientBindingNavigator.PositionItem = this.bindingNavigatorPositionItem;
            this.clientBindingNavigator.Size = new System.Drawing.Size(1588, 33);
            this.clientBindingNavigator.TabIndex = 0;
            this.clientBindingNavigator.Text = "bindingNavigator1";
            // 
            // clientBindingSource
            // 
            this.clientBindingSource.DataMember = "Client";
            // 
            // bindingNavigatorCountItem
            // 
            this.bindingNavigatorCountItem.Name = "bindingNavigatorCountItem";
            this.bindingNavigatorCountItem.Size = new System.Drawing.Size(54, 28);
            this.bindingNavigatorCountItem.Text = "of {0}";
            this.bindingNavigatorCountItem.ToolTipText = "Total number of items";
            // 
            // bindingNavigatorDeleteItem
            // 
            this.bindingNavigatorDeleteItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorDeleteItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorDeleteItem.Image")));
            this.bindingNavigatorDeleteItem.Name = "bindingNavigatorDeleteItem";
            this.bindingNavigatorDeleteItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorDeleteItem.Size = new System.Drawing.Size(34, 28);
            this.bindingNavigatorDeleteItem.Text = "Delete";
            // 
            // bindingNavigatorMoveFirstItem
            // 
            this.bindingNavigatorMoveFirstItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveFirstItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveFirstItem.Image")));
            this.bindingNavigatorMoveFirstItem.Name = "bindingNavigatorMoveFirstItem";
            this.bindingNavigatorMoveFirstItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveFirstItem.Size = new System.Drawing.Size(34, 28);
            this.bindingNavigatorMoveFirstItem.Text = "Move first";
            // 
            // bindingNavigatorMovePreviousItem
            // 
            this.bindingNavigatorMovePreviousItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMovePreviousItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMovePreviousItem.Image")));
            this.bindingNavigatorMovePreviousItem.Name = "bindingNavigatorMovePreviousItem";
            this.bindingNavigatorMovePreviousItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMovePreviousItem.Size = new System.Drawing.Size(34, 28);
            this.bindingNavigatorMovePreviousItem.Text = "Move previous";
            // 
            // bindingNavigatorSeparator
            // 
            this.bindingNavigatorSeparator.Name = "bindingNavigatorSeparator";
            this.bindingNavigatorSeparator.Size = new System.Drawing.Size(6, 33);
            // 
            // bindingNavigatorPositionItem
            // 
            this.bindingNavigatorPositionItem.AccessibleName = "Position";
            this.bindingNavigatorPositionItem.AutoSize = false;
            this.bindingNavigatorPositionItem.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.bindingNavigatorPositionItem.Name = "bindingNavigatorPositionItem";
            this.bindingNavigatorPositionItem.Size = new System.Drawing.Size(50, 31);
            this.bindingNavigatorPositionItem.Text = "0";
            this.bindingNavigatorPositionItem.ToolTipText = "Current position";
            // 
            // bindingNavigatorSeparator1
            // 
            this.bindingNavigatorSeparator1.Name = "bindingNavigatorSeparator1";
            this.bindingNavigatorSeparator1.Size = new System.Drawing.Size(6, 33);
            // 
            // bindingNavigatorMoveNextItem
            // 
            this.bindingNavigatorMoveNextItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveNextItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveNextItem.Image")));
            this.bindingNavigatorMoveNextItem.Name = "bindingNavigatorMoveNextItem";
            this.bindingNavigatorMoveNextItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveNextItem.Size = new System.Drawing.Size(34, 28);
            this.bindingNavigatorMoveNextItem.Text = "Move next";
            // 
            // bindingNavigatorMoveLastItem
            // 
            this.bindingNavigatorMoveLastItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.bindingNavigatorMoveLastItem.Image = ((System.Drawing.Image)(resources.GetObject("bindingNavigatorMoveLastItem.Image")));
            this.bindingNavigatorMoveLastItem.Name = "bindingNavigatorMoveLastItem";
            this.bindingNavigatorMoveLastItem.RightToLeftAutoMirrorImage = true;
            this.bindingNavigatorMoveLastItem.Size = new System.Drawing.Size(34, 28);
            this.bindingNavigatorMoveLastItem.Text = "Move last";
            // 
            // bindingNavigatorSeparator2
            // 
            this.bindingNavigatorSeparator2.Name = "bindingNavigatorSeparator2";
            this.bindingNavigatorSeparator2.Size = new System.Drawing.Size(6, 33);
            // 
            // clientBindingNavigatorSaveItem
            // 
            this.clientBindingNavigatorSaveItem.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.clientBindingNavigatorSaveItem.Image = ((System.Drawing.Image)(resources.GetObject("clientBindingNavigatorSaveItem.Image")));
            this.clientBindingNavigatorSaveItem.Name = "clientBindingNavigatorSaveItem";
            this.clientBindingNavigatorSaveItem.Size = new System.Drawing.Size(34, 28);
            this.clientBindingNavigatorSaveItem.Text = "Save Data";
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(24, 269);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(75, 30);
            this.addBtn.TabIndex = 2;
            this.addBtn.Text = "Add";
            this.addBtn.UseVisualStyleBackColor = true;
            this.addBtn.Click += new System.EventHandler(this.addBtn_Click);
            // 
            // fNameLbl
            // 
            this.fNameLbl.AutoSize = true;
            this.fNameLbl.Location = new System.Drawing.Point(42, 25);
            this.fNameLbl.Name = "fNameLbl";
            this.fNameLbl.Size = new System.Drawing.Size(86, 20);
            this.fNameLbl.TabIndex = 3;
            this.fNameLbl.Text = "First Name";
            // 
            // fNameTBox
            // 
            this.fNameTBox.Location = new System.Drawing.Point(142, 25);
            this.fNameTBox.Name = "fNameTBox";
            this.fNameTBox.Size = new System.Drawing.Size(100, 26);
            this.fNameTBox.TabIndex = 4;
            // 
            // lNameLbl
            // 
            this.lNameLbl.AutoSize = true;
            this.lNameLbl.Location = new System.Drawing.Point(42, 65);
            this.lNameLbl.Name = "lNameLbl";
            this.lNameLbl.Size = new System.Drawing.Size(86, 20);
            this.lNameLbl.TabIndex = 6;
            this.lNameLbl.Text = "Last Name";
            // 
            // addressLbl
            // 
            this.addressLbl.AutoSize = true;
            this.addressLbl.Location = new System.Drawing.Point(60, 105);
            this.addressLbl.Name = "addressLbl";
            this.addressLbl.Size = new System.Drawing.Size(68, 20);
            this.addressLbl.TabIndex = 7;
            this.addressLbl.Text = "Address";
            // 
            // phoneNumLbl
            // 
            this.phoneNumLbl.AutoSize = true;
            this.phoneNumLbl.Location = new System.Drawing.Point(13, 145);
            this.phoneNumLbl.Name = "phoneNumLbl";
            this.phoneNumLbl.Size = new System.Drawing.Size(115, 20);
            this.phoneNumLbl.TabIndex = 8;
            this.phoneNumLbl.Text = "Phone Number";
            // 
            // emailLbl
            // 
            this.emailLbl.AutoSize = true;
            this.emailLbl.Location = new System.Drawing.Point(80, 185);
            this.emailLbl.Name = "emailLbl";
            this.emailLbl.Size = new System.Drawing.Size(48, 20);
            this.emailLbl.TabIndex = 9;
            this.emailLbl.Text = "Email";
            // 
            // lNameTBox
            // 
            this.lNameTBox.Location = new System.Drawing.Point(142, 65);
            this.lNameTBox.Name = "lNameTBox";
            this.lNameTBox.Size = new System.Drawing.Size(100, 26);
            this.lNameTBox.TabIndex = 10;
            // 
            // addressTBox
            // 
            this.addressTBox.Location = new System.Drawing.Point(142, 105);
            this.addressTBox.Name = "addressTBox";
            this.addressTBox.Size = new System.Drawing.Size(100, 26);
            this.addressTBox.TabIndex = 11;
            // 
            // pNumTBox
            // 
            this.pNumTBox.Location = new System.Drawing.Point(142, 145);
            this.pNumTBox.Name = "pNumTBox";
            this.pNumTBox.Size = new System.Drawing.Size(100, 26);
            this.pNumTBox.TabIndex = 12;
            // 
            // emailTBox
            // 
            this.emailTBox.Location = new System.Drawing.Point(142, 185);
            this.emailTBox.Name = "emailTBox";
            this.emailTBox.Size = new System.Drawing.Size(100, 26);
            this.emailTBox.TabIndex = 13;
            // 
            // FilePath
            // 
            this.FilePath.AutoSize = true;
            this.FilePath.Location = new System.Drawing.Point(18, 392);
            this.FilePath.Name = "FilePath";
            this.FilePath.Size = new System.Drawing.Size(86, 20);
            this.FilePath.TabIndex = 14;
            this.FilePath.Text = "First Name";
            // 
            // ClientDataDisplay
            // 
            this.ClientDataDisplay.AllowUserToAddRows = false;
            this.ClientDataDisplay.AllowUserToDeleteRows = false;
            this.ClientDataDisplay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ClientDataDisplay.Location = new System.Drawing.Point(12, 40);
            this.ClientDataDisplay.Name = "ClientDataDisplay";
            this.ClientDataDisplay.ReadOnly = true;
            this.ClientDataDisplay.RowHeadersWidth = 62;
            this.ClientDataDisplay.RowTemplate.Height = 28;
            this.ClientDataDisplay.Size = new System.Drawing.Size(729, 220);
            this.ClientDataDisplay.TabIndex = 15;
            // 
            // editBtn
            // 
            this.editBtn.Location = new System.Drawing.Point(105, 269);
            this.editBtn.Name = "editBtn";
            this.editBtn.Size = new System.Drawing.Size(75, 30);
            this.editBtn.TabIndex = 16;
            this.editBtn.Text = "Edit";
            this.editBtn.UseVisualStyleBackColor = true;
            this.editBtn.Click += new System.EventHandler(this.editBtn_Click);
            // 
            // deleteBtn
            // 
            this.deleteBtn.Location = new System.Drawing.Point(186, 269);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(75, 30);
            this.deleteBtn.TabIndex = 17;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = true;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // addGroupBox
            // 
            this.addGroupBox.Controls.Add(this.label7);
            this.addGroupBox.Controls.Add(this.pCategoryComboBox);
            this.addGroupBox.Controls.Add(this.fNameTBox);
            this.addGroupBox.Controls.Add(this.deleteBtn);
            this.addGroupBox.Controls.Add(this.addBtn);
            this.addGroupBox.Controls.Add(this.editBtn);
            this.addGroupBox.Controls.Add(this.fNameLbl);
            this.addGroupBox.Controls.Add(this.lNameLbl);
            this.addGroupBox.Controls.Add(this.addressLbl);
            this.addGroupBox.Controls.Add(this.emailTBox);
            this.addGroupBox.Controls.Add(this.phoneNumLbl);
            this.addGroupBox.Controls.Add(this.pNumTBox);
            this.addGroupBox.Controls.Add(this.emailLbl);
            this.addGroupBox.Controls.Add(this.addressTBox);
            this.addGroupBox.Controls.Add(this.lNameTBox);
            this.addGroupBox.Location = new System.Drawing.Point(757, 22);
            this.addGroupBox.Name = "addGroupBox";
            this.addGroupBox.Size = new System.Drawing.Size(283, 322);
            this.addGroupBox.TabIndex = 18;
            this.addGroupBox.TabStop = false;
            this.addGroupBox.Text = "Add New Entry";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(37, 225);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(91, 20);
            this.label7.TabIndex = 22;
            this.label7.Text = "P. Category";
            // 
            // pCategoryComboBox
            // 
            this.pCategoryComboBox.FormattingEnabled = true;
            this.pCategoryComboBox.Items.AddRange(new object[] {
            "Client",
            "Admin"});
            this.pCategoryComboBox.Location = new System.Drawing.Point(142, 225);
            this.pCategoryComboBox.Name = "pCategoryComboBox";
            this.pCategoryComboBox.Size = new System.Drawing.Size(100, 28);
            this.pCategoryComboBox.TabIndex = 21;
            this.pCategoryComboBox.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // editGroupBox
            // 
            this.editGroupBox.Controls.Add(this.label8);
            this.editGroupBox.Controls.Add(this.pCategoryEditComboBox);
            this.editGroupBox.Controls.Add(this.label6);
            this.editGroupBox.Controls.Add(this.idEditTBox);
            this.editGroupBox.Controls.Add(this.IDEditLbl);
            this.editGroupBox.Controls.Add(this.fNameEditTBox);
            this.editGroupBox.Controls.Add(this.closeEditBtn);
            this.editGroupBox.Controls.Add(this.editEditButton);
            this.editGroupBox.Controls.Add(this.label1);
            this.editGroupBox.Controls.Add(this.label2);
            this.editGroupBox.Controls.Add(this.label3);
            this.editGroupBox.Controls.Add(this.emailEditTBox);
            this.editGroupBox.Controls.Add(this.label4);
            this.editGroupBox.Controls.Add(this.pNumEditTBox);
            this.editGroupBox.Controls.Add(this.label5);
            this.editGroupBox.Controls.Add(this.addressEditTBox);
            this.editGroupBox.Controls.Add(this.lNameEditTBox);
            this.editGroupBox.Location = new System.Drawing.Point(757, 12);
            this.editGroupBox.Name = "editGroupBox";
            this.editGroupBox.Size = new System.Drawing.Size(283, 400);
            this.editGroupBox.TabIndex = 19;
            this.editGroupBox.TabStop = false;
            this.editGroupBox.Text = "Edit Existing Entry";
            this.editGroupBox.Visible = false;
            this.editGroupBox.Enter += new System.EventHandler(this.editGroupBox_Enter);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(37, 314);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(91, 20);
            this.label8.TabIndex = 24;
            this.label8.Text = "P. Category";
            // 
            // pCategoryEditComboBox
            // 
            this.pCategoryEditComboBox.FormattingEnabled = true;
            this.pCategoryEditComboBox.Items.AddRange(new object[] {
            "Client",
            "Admin"});
            this.pCategoryEditComboBox.Location = new System.Drawing.Point(142, 314);
            this.pCategoryEditComboBox.Name = "pCategoryEditComboBox";
            this.pCategoryEditComboBox.Size = new System.Drawing.Size(100, 28);
            this.pCategoryEditComboBox.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(67, 81);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(153, 20);
            this.label6.TabIndex = 20;
            this.label6.Text = "-- New Information --";
            this.label6.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // idEditTBox
            // 
            this.idEditTBox.Location = new System.Drawing.Point(145, 32);
            this.idEditTBox.Name = "idEditTBox";
            this.idEditTBox.Size = new System.Drawing.Size(100, 26);
            this.idEditTBox.TabIndex = 19;
            // 
            // IDEditLbl
            // 
            this.IDEditLbl.AutoSize = true;
            this.IDEditLbl.Location = new System.Drawing.Point(58, 32);
            this.IDEditLbl.Name = "IDEditLbl";
            this.IDEditLbl.Size = new System.Drawing.Size(70, 20);
            this.IDEditLbl.TabIndex = 18;
            this.IDEditLbl.Text = "Client ID";
            // 
            // fNameEditTBox
            // 
            this.fNameEditTBox.Location = new System.Drawing.Point(142, 114);
            this.fNameEditTBox.Name = "fNameEditTBox";
            this.fNameEditTBox.Size = new System.Drawing.Size(100, 26);
            this.fNameEditTBox.TabIndex = 4;
            // 
            // closeEditBtn
            // 
            this.closeEditBtn.Location = new System.Drawing.Point(145, 359);
            this.closeEditBtn.Name = "closeEditBtn";
            this.closeEditBtn.Size = new System.Drawing.Size(75, 30);
            this.closeEditBtn.TabIndex = 17;
            this.closeEditBtn.Text = "Close";
            this.closeEditBtn.UseVisualStyleBackColor = true;
            this.closeEditBtn.Click += new System.EventHandler(this.closeEditBtn_Click);
            // 
            // editEditButton
            // 
            this.editEditButton.Location = new System.Drawing.Point(64, 359);
            this.editEditButton.Name = "editEditButton";
            this.editEditButton.Size = new System.Drawing.Size(75, 30);
            this.editEditButton.TabIndex = 16;
            this.editEditButton.Text = "Edit";
            this.editEditButton.UseVisualStyleBackColor = true;
            this.editEditButton.Click += new System.EventHandler(this.editEditButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(42, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 20);
            this.label1.TabIndex = 3;
            this.label1.Text = "First Name";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(42, 154);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(86, 20);
            this.label2.TabIndex = 6;
            this.label2.Text = "Last Name";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(60, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 20);
            this.label3.TabIndex = 7;
            this.label3.Text = "Address";
            // 
            // emailEditTBox
            // 
            this.emailEditTBox.Location = new System.Drawing.Point(142, 274);
            this.emailEditTBox.Name = "emailEditTBox";
            this.emailEditTBox.Size = new System.Drawing.Size(100, 26);
            this.emailEditTBox.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(13, 234);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(115, 20);
            this.label4.TabIndex = 8;
            this.label4.Text = "Phone Number";
            // 
            // pNumEditTBox
            // 
            this.pNumEditTBox.Location = new System.Drawing.Point(142, 234);
            this.pNumEditTBox.Name = "pNumEditTBox";
            this.pNumEditTBox.Size = new System.Drawing.Size(100, 26);
            this.pNumEditTBox.TabIndex = 12;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(80, 274);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(48, 20);
            this.label5.TabIndex = 9;
            this.label5.Text = "Email";
            // 
            // addressEditTBox
            // 
            this.addressEditTBox.Location = new System.Drawing.Point(142, 194);
            this.addressEditTBox.Name = "addressEditTBox";
            this.addressEditTBox.Size = new System.Drawing.Size(100, 26);
            this.addressEditTBox.TabIndex = 11;
            // 
            // lNameEditTBox
            // 
            this.lNameEditTBox.Location = new System.Drawing.Point(142, 154);
            this.lNameEditTBox.Name = "lNameEditTBox";
            this.lNameEditTBox.Size = new System.Drawing.Size(100, 26);
            this.lNameEditTBox.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.exportFileType);
            this.groupBox1.Controls.Add(this.exportButton);
            this.groupBox1.Controls.Add(this.importButton);
            this.groupBox1.Location = new System.Drawing.Point(22, 266);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(318, 78);
            this.groupBox1.TabIndex = 20;
            this.groupBox1.TabStop = false;
            // 
            // importButton
            // 
            this.importButton.Location = new System.Drawing.Point(17, 25);
            this.importButton.Name = "importButton";
            this.importButton.Size = new System.Drawing.Size(75, 30);
            this.importButton.TabIndex = 25;
            this.importButton.Text = "Import";
            this.importButton.UseVisualStyleBackColor = true;
            this.importButton.Click += new System.EventHandler(this.importButton_Click);
            // 
            // exportButton
            // 
            this.exportButton.Location = new System.Drawing.Point(98, 25);
            this.exportButton.Name = "exportButton";
            this.exportButton.Size = new System.Drawing.Size(75, 30);
            this.exportButton.TabIndex = 26;
            this.exportButton.Text = "Export";
            this.exportButton.UseVisualStyleBackColor = true;
            this.exportButton.Click += new System.EventHandler(this.exportButton_Click);
            // 
            // exportFileType
            // 
            this.exportFileType.FormattingEnabled = true;
            this.exportFileType.Items.AddRange(new object[] {
            "CSV",
            "TXT"});
            this.exportFileType.Location = new System.Drawing.Point(179, 27);
            this.exportFileType.Name = "exportFileType";
            this.exportFileType.Size = new System.Drawing.Size(121, 28);
            this.exportFileType.TabIndex = 27;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1588, 519);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.editGroupBox);
            this.Controls.Add(this.addGroupBox);
            this.Controls.Add(this.ClientDataDisplay);
            this.Controls.Add(this.FilePath);
            this.Controls.Add(this.clientBindingNavigator);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.clientBindingNavigator)).EndInit();
            this.clientBindingNavigator.ResumeLayout(false);
            this.clientBindingNavigator.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.clientBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ClientDataDisplay)).EndInit();
            this.addGroupBox.ResumeLayout(false);
            this.addGroupBox.PerformLayout();
            this.editGroupBox.ResumeLayout(false);
            this.editGroupBox.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.BindingSource clientBindingSource;
        private System.Windows.Forms.BindingNavigator clientBindingNavigator;
        private System.Windows.Forms.ToolStripLabel bindingNavigatorCountItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorDeleteItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveFirstItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMovePreviousItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator;
        private System.Windows.Forms.ToolStripTextBox bindingNavigatorPositionItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator1;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveNextItem;
        private System.Windows.Forms.ToolStripButton bindingNavigatorMoveLastItem;
        private System.Windows.Forms.ToolStripSeparator bindingNavigatorSeparator2;
        private System.Windows.Forms.ToolStripButton clientBindingNavigatorSaveItem;
        private System.Windows.Forms.Button addBtn;
        private System.Windows.Forms.Label fNameLbl;
        private System.Windows.Forms.TextBox fNameTBox;
        private System.Windows.Forms.Label lNameLbl;
        private System.Windows.Forms.Label addressLbl;
        private System.Windows.Forms.Label phoneNumLbl;
        private System.Windows.Forms.Label emailLbl;
        private System.Windows.Forms.TextBox lNameTBox;
        private System.Windows.Forms.TextBox addressTBox;
        private System.Windows.Forms.TextBox pNumTBox;
        private System.Windows.Forms.TextBox emailTBox;
        private System.Windows.Forms.Label FilePath;
        private System.Windows.Forms.DataGridView ClientDataDisplay;
        private System.Windows.Forms.Button editBtn;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.GroupBox addGroupBox;
        private System.Windows.Forms.GroupBox editGroupBox;
        private System.Windows.Forms.TextBox fNameEditTBox;
        private System.Windows.Forms.Button closeEditBtn;
        private System.Windows.Forms.Button editEditButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox emailEditTBox;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox pNumEditTBox;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox addressEditTBox;
        private System.Windows.Forms.TextBox lNameEditTBox;
        private System.Windows.Forms.TextBox idEditTBox;
        private System.Windows.Forms.Label IDEditLbl;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox pCategoryComboBox;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox pCategoryEditComboBox;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button exportButton;
        private System.Windows.Forms.Button importButton;
        private System.Windows.Forms.ComboBox exportFileType;
    }
}

