namespace fitFusionApp2
{
    partial class Confirmation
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
            this.membersBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.fitFusionDBv2DataSet = new fitFusionApp2.FitFusionDBv2DataSet();
            this.membersTableAdapter = new fitFusionApp2.FitFusionDBv2DataSetTableAdapters.MembersTableAdapter();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.memberIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.titleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.forenameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.surnameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.phoneNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.houseNumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.streetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.townCityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.postCodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.memberShipTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.additionalPerksDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.paymentMethodDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalPaymentAmountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.membersBindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.fitFusionConnectionv2DataSet = new fitFusionApp2.FitFusionConnectionv2DataSet();
            this.membersTableAdapter1 = new fitFusionApp2.FitFusionConnectionv2DataSetTableAdapters.MembersTableAdapter();
            this.btnWelcome_Exit = new System.Windows.Forms.Button();
            this.btnConfirm = new System.Windows.Forms.Button();
            this.btnAmend = new System.Windows.Forms.Button();
            this.lblConfirmation_MonthlyCost_Amount = new System.Windows.Forms.Label();
            this.lblConfirmation_AdditionalPerks_Selected = new System.Windows.Forms.Label();
            this.lblConfirmation_Email = new System.Windows.Forms.Label();
            this.lblConfirmation_name = new System.Windows.Forms.Label();
            this.lblConfirmation_Title = new System.Windows.Forms.Label();
            this.lblConfirmation_MemberShipType_Selected = new System.Windows.Forms.Label();
            this.lblConfirmation_MonthlyCost = new System.Windows.Forms.Label();
            this.lblConfirmation_MemberShipType = new System.Windows.Forms.Label();
            this.lblConfirmation_AdditionalPerks = new System.Windows.Forms.Label();
            this.lblConfirmationPersonalInformation = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnConfirmation_BackToMain = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.membersBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitFusionDBv2DataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.membersBindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitFusionConnectionv2DataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // membersBindingSource
            // 
            this.membersBindingSource.DataMember = "Members";
            this.membersBindingSource.DataSource = this.fitFusionDBv2DataSet;
            // 
            // fitFusionDBv2DataSet
            // 
            this.fitFusionDBv2DataSet.DataSetName = "FitFusionDBv2DataSet";
            this.fitFusionDBv2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // membersTableAdapter
            // 
            this.membersTableAdapter.ClearBeforeFill = true;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.memberIDDataGridViewTextBoxColumn,
            this.titleDataGridViewTextBoxColumn,
            this.forenameDataGridViewTextBoxColumn,
            this.surnameDataGridViewTextBoxColumn,
            this.ageDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.phoneNumberDataGridViewTextBoxColumn,
            this.houseNumberDataGridViewTextBoxColumn,
            this.streetDataGridViewTextBoxColumn,
            this.townCityDataGridViewTextBoxColumn,
            this.postCodeDataGridViewTextBoxColumn,
            this.memberShipTypeDataGridViewTextBoxColumn,
            this.additionalPerksDataGridViewTextBoxColumn,
            this.paymentMethodDataGridViewTextBoxColumn,
            this.totalPaymentAmountDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.membersBindingSource1;
            this.dataGridView1.Location = new System.Drawing.Point(53, 320);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(934, 277);
            this.dataGridView1.TabIndex = 0;
            // 
            // memberIDDataGridViewTextBoxColumn
            // 
            this.memberIDDataGridViewTextBoxColumn.DataPropertyName = "MemberID";
            this.memberIDDataGridViewTextBoxColumn.HeaderText = "MemberID";
            this.memberIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.memberIDDataGridViewTextBoxColumn.Name = "memberIDDataGridViewTextBoxColumn";
            this.memberIDDataGridViewTextBoxColumn.ReadOnly = true;
            this.memberIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // titleDataGridViewTextBoxColumn
            // 
            this.titleDataGridViewTextBoxColumn.DataPropertyName = "Title";
            this.titleDataGridViewTextBoxColumn.HeaderText = "Title";
            this.titleDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.titleDataGridViewTextBoxColumn.Name = "titleDataGridViewTextBoxColumn";
            this.titleDataGridViewTextBoxColumn.Width = 125;
            // 
            // forenameDataGridViewTextBoxColumn
            // 
            this.forenameDataGridViewTextBoxColumn.DataPropertyName = "Forename";
            this.forenameDataGridViewTextBoxColumn.HeaderText = "Forename";
            this.forenameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.forenameDataGridViewTextBoxColumn.Name = "forenameDataGridViewTextBoxColumn";
            this.forenameDataGridViewTextBoxColumn.Width = 125;
            // 
            // surnameDataGridViewTextBoxColumn
            // 
            this.surnameDataGridViewTextBoxColumn.DataPropertyName = "Surname";
            this.surnameDataGridViewTextBoxColumn.HeaderText = "Surname";
            this.surnameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.surnameDataGridViewTextBoxColumn.Name = "surnameDataGridViewTextBoxColumn";
            this.surnameDataGridViewTextBoxColumn.Width = 125;
            // 
            // ageDataGridViewTextBoxColumn
            // 
            this.ageDataGridViewTextBoxColumn.DataPropertyName = "Age";
            this.ageDataGridViewTextBoxColumn.HeaderText = "Age";
            this.ageDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ageDataGridViewTextBoxColumn.Name = "ageDataGridViewTextBoxColumn";
            this.ageDataGridViewTextBoxColumn.Width = 125;
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "Email";
            this.emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            this.emailDataGridViewTextBoxColumn.Width = 125;
            // 
            // phoneNumberDataGridViewTextBoxColumn
            // 
            this.phoneNumberDataGridViewTextBoxColumn.DataPropertyName = "PhoneNumber";
            this.phoneNumberDataGridViewTextBoxColumn.HeaderText = "PhoneNumber";
            this.phoneNumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.phoneNumberDataGridViewTextBoxColumn.Name = "phoneNumberDataGridViewTextBoxColumn";
            this.phoneNumberDataGridViewTextBoxColumn.Width = 125;
            // 
            // houseNumberDataGridViewTextBoxColumn
            // 
            this.houseNumberDataGridViewTextBoxColumn.DataPropertyName = "HouseNumber";
            this.houseNumberDataGridViewTextBoxColumn.HeaderText = "HouseNumber";
            this.houseNumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.houseNumberDataGridViewTextBoxColumn.Name = "houseNumberDataGridViewTextBoxColumn";
            this.houseNumberDataGridViewTextBoxColumn.Width = 125;
            // 
            // streetDataGridViewTextBoxColumn
            // 
            this.streetDataGridViewTextBoxColumn.DataPropertyName = "Street";
            this.streetDataGridViewTextBoxColumn.HeaderText = "Street";
            this.streetDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.streetDataGridViewTextBoxColumn.Name = "streetDataGridViewTextBoxColumn";
            this.streetDataGridViewTextBoxColumn.Width = 125;
            // 
            // townCityDataGridViewTextBoxColumn
            // 
            this.townCityDataGridViewTextBoxColumn.DataPropertyName = "TownCity";
            this.townCityDataGridViewTextBoxColumn.HeaderText = "TownCity";
            this.townCityDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.townCityDataGridViewTextBoxColumn.Name = "townCityDataGridViewTextBoxColumn";
            this.townCityDataGridViewTextBoxColumn.Width = 125;
            // 
            // postCodeDataGridViewTextBoxColumn
            // 
            this.postCodeDataGridViewTextBoxColumn.DataPropertyName = "PostCode";
            this.postCodeDataGridViewTextBoxColumn.HeaderText = "PostCode";
            this.postCodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.postCodeDataGridViewTextBoxColumn.Name = "postCodeDataGridViewTextBoxColumn";
            this.postCodeDataGridViewTextBoxColumn.Width = 125;
            // 
            // memberShipTypeDataGridViewTextBoxColumn
            // 
            this.memberShipTypeDataGridViewTextBoxColumn.DataPropertyName = "MemberShipType";
            this.memberShipTypeDataGridViewTextBoxColumn.HeaderText = "MemberShipType";
            this.memberShipTypeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.memberShipTypeDataGridViewTextBoxColumn.Name = "memberShipTypeDataGridViewTextBoxColumn";
            this.memberShipTypeDataGridViewTextBoxColumn.Width = 125;
            // 
            // additionalPerksDataGridViewTextBoxColumn
            // 
            this.additionalPerksDataGridViewTextBoxColumn.DataPropertyName = "AdditionalPerks";
            this.additionalPerksDataGridViewTextBoxColumn.HeaderText = "AdditionalPerks";
            this.additionalPerksDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.additionalPerksDataGridViewTextBoxColumn.Name = "additionalPerksDataGridViewTextBoxColumn";
            this.additionalPerksDataGridViewTextBoxColumn.Width = 125;
            // 
            // paymentMethodDataGridViewTextBoxColumn
            // 
            this.paymentMethodDataGridViewTextBoxColumn.DataPropertyName = "PaymentMethod";
            this.paymentMethodDataGridViewTextBoxColumn.HeaderText = "PaymentMethod";
            this.paymentMethodDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.paymentMethodDataGridViewTextBoxColumn.Name = "paymentMethodDataGridViewTextBoxColumn";
            this.paymentMethodDataGridViewTextBoxColumn.Width = 125;
            // 
            // totalPaymentAmountDataGridViewTextBoxColumn
            // 
            this.totalPaymentAmountDataGridViewTextBoxColumn.DataPropertyName = "TotalPaymentAmount";
            this.totalPaymentAmountDataGridViewTextBoxColumn.HeaderText = "TotalPaymentAmount";
            this.totalPaymentAmountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.totalPaymentAmountDataGridViewTextBoxColumn.Name = "totalPaymentAmountDataGridViewTextBoxColumn";
            this.totalPaymentAmountDataGridViewTextBoxColumn.Width = 125;
            // 
            // membersBindingSource1
            // 
            this.membersBindingSource1.DataMember = "Members";
            this.membersBindingSource1.DataSource = this.fitFusionConnectionv2DataSet;
            // 
            // fitFusionConnectionv2DataSet
            // 
            this.fitFusionConnectionv2DataSet.DataSetName = "FitFusionConnectionv2DataSet";
            this.fitFusionConnectionv2DataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // membersTableAdapter1
            // 
            this.membersTableAdapter1.ClearBeforeFill = true;
            // 
            // btnWelcome_Exit
            // 
            this.btnWelcome_Exit.BackColor = System.Drawing.SystemColors.WindowText;
            this.btnWelcome_Exit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnWelcome_Exit.FlatAppearance.BorderSize = 0;
            this.btnWelcome_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWelcome_Exit.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10F);
            this.btnWelcome_Exit.ForeColor = System.Drawing.SystemColors.Control;
            this.btnWelcome_Exit.Location = new System.Drawing.Point(995, 10);
            this.btnWelcome_Exit.Margin = new System.Windows.Forms.Padding(4);
            this.btnWelcome_Exit.Name = "btnWelcome_Exit";
            this.btnWelcome_Exit.Size = new System.Drawing.Size(30, 30);
            this.btnWelcome_Exit.TabIndex = 11;
            this.btnWelcome_Exit.Text = "X";
            this.btnWelcome_Exit.UseVisualStyleBackColor = false;
            this.btnWelcome_Exit.Click += new System.EventHandler(this.btnWelcome_Exit_Click);
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.MediumPurple;
            this.btnConfirm.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnConfirm.FlatAppearance.BorderSize = 5;
            this.btnConfirm.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.ForeColor = System.Drawing.Color.Orange;
            this.btnConfirm.Location = new System.Drawing.Point(720, 620);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(267, 60);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "SIGN UP";
            this.btnConfirm.UseVisualStyleBackColor = false;
            this.btnConfirm.Click += new System.EventHandler(this.btnConfirm_Click);
            // 
            // btnAmend
            // 
            this.btnAmend.BackColor = System.Drawing.Color.MediumPurple;
            this.btnAmend.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAmend.FlatAppearance.BorderSize = 5;
            this.btnAmend.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAmend.ForeColor = System.Drawing.SystemColors.Control;
            this.btnAmend.Location = new System.Drawing.Point(53, 620);
            this.btnAmend.Margin = new System.Windows.Forms.Padding(4);
            this.btnAmend.Name = "btnAmend";
            this.btnAmend.Size = new System.Drawing.Size(267, 60);
            this.btnAmend.TabIndex = 9;
            this.btnAmend.Text = "AMEND";
            this.btnAmend.UseVisualStyleBackColor = false;
            this.btnAmend.Click += new System.EventHandler(this.btnAmend_Click);
            // 
            // lblConfirmation_MonthlyCost_Amount
            // 
            this.lblConfirmation_MonthlyCost_Amount.AutoSize = true;
            this.lblConfirmation_MonthlyCost_Amount.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_MonthlyCost_Amount.ForeColor = System.Drawing.Color.Orange;
            this.lblConfirmation_MonthlyCost_Amount.Location = new System.Drawing.Point(860, 178);
            this.lblConfirmation_MonthlyCost_Amount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmation_MonthlyCost_Amount.Name = "lblConfirmation_MonthlyCost_Amount";
            this.lblConfirmation_MonthlyCost_Amount.Size = new System.Drawing.Size(62, 23);
            this.lblConfirmation_MonthlyCost_Amount.TabIndex = 31;
            this.lblConfirmation_MonthlyCost_Amount.Text = "£Cost";
            // 
            // lblConfirmation_AdditionalPerks_Selected
            // 
            this.lblConfirmation_AdditionalPerks_Selected.AutoSize = true;
            this.lblConfirmation_AdditionalPerks_Selected.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_AdditionalPerks_Selected.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_AdditionalPerks_Selected.Location = new System.Drawing.Point(383, 138);
            this.lblConfirmation_AdditionalPerks_Selected.MaximumSize = new System.Drawing.Size(200, 80);
            this.lblConfirmation_AdditionalPerks_Selected.Name = "lblConfirmation_AdditionalPerks_Selected";
            this.lblConfirmation_AdditionalPerks_Selected.Size = new System.Drawing.Size(49, 19);
            this.lblConfirmation_AdditionalPerks_Selected.TabIndex = 30;
            this.lblConfirmation_AdditionalPerks_Selected.Text = "perks";
            // 
            // lblConfirmation_Email
            // 
            this.lblConfirmation_Email.AutoSize = true;
            this.lblConfirmation_Email.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_Email.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_Email.Location = new System.Drawing.Point(81, 178);
            this.lblConfirmation_Email.Name = "lblConfirmation_Email";
            this.lblConfirmation_Email.Size = new System.Drawing.Size(56, 23);
            this.lblConfirmation_Email.TabIndex = 29;
            this.lblConfirmation_Email.Text = "email";
            // 
            // lblConfirmation_name
            // 
            this.lblConfirmation_name.AutoSize = true;
            this.lblConfirmation_name.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_name.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_name.Location = new System.Drawing.Point(128, 138);
            this.lblConfirmation_name.Name = "lblConfirmation_name";
            this.lblConfirmation_name.Size = new System.Drawing.Size(58, 23);
            this.lblConfirmation_name.TabIndex = 28;
            this.lblConfirmation_name.Text = "name";
            // 
            // lblConfirmation_Title
            // 
            this.lblConfirmation_Title.AutoSize = true;
            this.lblConfirmation_Title.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_Title.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_Title.Location = new System.Drawing.Point(81, 138);
            this.lblConfirmation_Title.Name = "lblConfirmation_Title";
            this.lblConfirmation_Title.Size = new System.Drawing.Size(41, 23);
            this.lblConfirmation_Title.TabIndex = 27;
            this.lblConfirmation_Title.Text = "title";
            // 
            // lblConfirmation_MemberShipType_Selected
            // 
            this.lblConfirmation_MemberShipType_Selected.AutoSize = true;
            this.lblConfirmation_MemberShipType_Selected.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_MemberShipType_Selected.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_MemberShipType_Selected.Location = new System.Drawing.Point(716, 138);
            this.lblConfirmation_MemberShipType_Selected.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmation_MemberShipType_Selected.Name = "lblConfirmation_MemberShipType_Selected";
            this.lblConfirmation_MemberShipType_Selected.Size = new System.Drawing.Size(77, 23);
            this.lblConfirmation_MemberShipType_Selected.TabIndex = 26;
            this.lblConfirmation_MemberShipType_Selected.Text = "Student";
            // 
            // lblConfirmation_MonthlyCost
            // 
            this.lblConfirmation_MonthlyCost.AutoSize = true;
            this.lblConfirmation_MonthlyCost.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_MonthlyCost.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_MonthlyCost.Location = new System.Drawing.Point(716, 178);
            this.lblConfirmation_MonthlyCost.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmation_MonthlyCost.Name = "lblConfirmation_MonthlyCost";
            this.lblConfirmation_MonthlyCost.Size = new System.Drawing.Size(136, 23);
            this.lblConfirmation_MonthlyCost.TabIndex = 25;
            this.lblConfirmation_MonthlyCost.Text = "Monthly Cost";
            // 
            // lblConfirmation_MemberShipType
            // 
            this.lblConfirmation_MemberShipType.AutoSize = true;
            this.lblConfirmation_MemberShipType.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_MemberShipType.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_MemberShipType.Location = new System.Drawing.Point(716, 96);
            this.lblConfirmation_MemberShipType.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmation_MemberShipType.Name = "lblConfirmation_MemberShipType";
            this.lblConfirmation_MemberShipType.Size = new System.Drawing.Size(186, 23);
            this.lblConfirmation_MemberShipType.TabIndex = 24;
            this.lblConfirmation_MemberShipType.Text = "Membership Type";
            // 
            // lblConfirmation_AdditionalPerks
            // 
            this.lblConfirmation_AdditionalPerks.AutoSize = true;
            this.lblConfirmation_AdditionalPerks.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmation_AdditionalPerks.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmation_AdditionalPerks.Location = new System.Drawing.Point(383, 96);
            this.lblConfirmation_AdditionalPerks.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmation_AdditionalPerks.Name = "lblConfirmation_AdditionalPerks";
            this.lblConfirmation_AdditionalPerks.Size = new System.Drawing.Size(169, 23);
            this.lblConfirmation_AdditionalPerks.TabIndex = 23;
            this.lblConfirmation_AdditionalPerks.Text = "Additional Perks";
            // 
            // lblConfirmationPersonalInformation
            // 
            this.lblConfirmationPersonalInformation.AutoSize = true;
            this.lblConfirmationPersonalInformation.Font = new System.Drawing.Font("Arial Rounded MT Bold", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmationPersonalInformation.ForeColor = System.Drawing.SystemColors.Control;
            this.lblConfirmationPersonalInformation.Location = new System.Drawing.Point(80, 96);
            this.lblConfirmationPersonalInformation.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblConfirmationPersonalInformation.Name = "lblConfirmationPersonalInformation";
            this.lblConfirmationPersonalInformation.Size = new System.Drawing.Size(213, 23);
            this.lblConfirmationPersonalInformation.TabIndex = 22;
            this.lblConfirmationPersonalInformation.Text = "Personal Information";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Orange;
            this.label1.Location = new System.Drawing.Point(382, 44);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(305, 28);
            this.label1.TabIndex = 21;
            this.label1.Text = "MEMBERSHIP SUMMARY";
            // 
            // btnConfirmation_BackToMain
            // 
            this.btnConfirmation_BackToMain.BackColor = System.Drawing.Color.MediumPurple;
            this.btnConfirmation_BackToMain.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnConfirmation_BackToMain.FlatAppearance.BorderSize = 5;
            this.btnConfirmation_BackToMain.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmation_BackToMain.ForeColor = System.Drawing.SystemColors.Control;
            this.btnConfirmation_BackToMain.Location = new System.Drawing.Point(387, 620);
            this.btnConfirmation_BackToMain.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirmation_BackToMain.Name = "btnConfirmation_BackToMain";
            this.btnConfirmation_BackToMain.Size = new System.Drawing.Size(267, 60);
            this.btnConfirmation_BackToMain.TabIndex = 32;
            this.btnConfirmation_BackToMain.Text = "BACK TO MAIN";
            this.btnConfirmation_BackToMain.UseVisualStyleBackColor = false;
            this.btnConfirmation_BackToMain.Click += new System.EventHandler(this.btnConfirmation_BackToMain_Click);
            // 
            // Confirmation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.ClientSize = new System.Drawing.Size(1045, 690);
            this.Controls.Add(this.btnConfirmation_BackToMain);
            this.Controls.Add(this.lblConfirmation_MonthlyCost_Amount);
            this.Controls.Add(this.lblConfirmation_AdditionalPerks_Selected);
            this.Controls.Add(this.lblConfirmation_Email);
            this.Controls.Add(this.lblConfirmation_name);
            this.Controls.Add(this.lblConfirmation_Title);
            this.Controls.Add(this.lblConfirmation_MemberShipType_Selected);
            this.Controls.Add(this.lblConfirmation_MonthlyCost);
            this.Controls.Add(this.lblConfirmation_MemberShipType);
            this.Controls.Add(this.lblConfirmation_AdditionalPerks);
            this.Controls.Add(this.lblConfirmationPersonalInformation);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnWelcome_Exit);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnAmend);
            this.Controls.Add(this.dataGridView1);
            this.ForeColor = System.Drawing.SystemColors.ControlText;
            this.Name = "Confirmation";
            this.Text = "MEMBERSHIP SUMMARY";
            this.Load += new System.EventHandler(this.Confirmation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.membersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitFusionDBv2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.membersBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitFusionConnectionv2DataSet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private FitFusionDBv2DataSet fitFusionDBv2DataSet;
        private System.Windows.Forms.BindingSource membersBindingSource;
        private FitFusionDBv2DataSetTableAdapters.MembersTableAdapter membersTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView1;
        private FitFusionConnectionv2DataSet fitFusionConnectionv2DataSet;
        private System.Windows.Forms.BindingSource membersBindingSource1;
        private FitFusionConnectionv2DataSetTableAdapters.MembersTableAdapter membersTableAdapter1;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn titleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn forenameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn surnameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn phoneNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn houseNumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn streetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn townCityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn postCodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn memberShipTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn additionalPerksDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn paymentMethodDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalPaymentAmountDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnWelcome_Exit;
        private System.Windows.Forms.Button btnConfirm;
        private System.Windows.Forms.Button btnAmend;
        private System.Windows.Forms.Label lblConfirmation_MonthlyCost_Amount;
        private System.Windows.Forms.Label lblConfirmation_AdditionalPerks_Selected;
        private System.Windows.Forms.Label lblConfirmation_Email;
        private System.Windows.Forms.Label lblConfirmation_name;
        private System.Windows.Forms.Label lblConfirmation_Title;
        private System.Windows.Forms.Label lblConfirmation_MemberShipType_Selected;
        private System.Windows.Forms.Label lblConfirmation_MonthlyCost;
        private System.Windows.Forms.Label lblConfirmation_MemberShipType;
        private System.Windows.Forms.Label lblConfirmation_AdditionalPerks;
        private System.Windows.Forms.Label lblConfirmationPersonalInformation;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnConfirmation_BackToMain;
    }
}