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
            this.dataGridView1.Location = new System.Drawing.Point(2, 321);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1042, 220);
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
            this.btnWelcome_Exit.BackColor = System.Drawing.Color.MediumPurple;
            this.btnWelcome_Exit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnWelcome_Exit.FlatAppearance.BorderSize = 5;
            this.btnWelcome_Exit.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnWelcome_Exit.Location = new System.Drawing.Point(720, 620);
            this.btnWelcome_Exit.Margin = new System.Windows.Forms.Padding(4);
            this.btnWelcome_Exit.Name = "btnWelcome_Exit";
            this.btnWelcome_Exit.Size = new System.Drawing.Size(267, 60);
            this.btnWelcome_Exit.TabIndex = 11;
            this.btnWelcome_Exit.Text = "EXIT";
            this.btnWelcome_Exit.UseVisualStyleBackColor = false;
            // 
            // btnConfirm
            // 
            this.btnConfirm.BackColor = System.Drawing.Color.MediumPurple;
            this.btnConfirm.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnConfirm.FlatAppearance.BorderSize = 5;
            this.btnConfirm.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirm.ForeColor = System.Drawing.Color.Orange;
            this.btnConfirm.Location = new System.Drawing.Point(387, 620);
            this.btnConfirm.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirm.Name = "btnConfirm";
            this.btnConfirm.Size = new System.Drawing.Size(267, 60);
            this.btnConfirm.TabIndex = 10;
            this.btnConfirm.Text = "SIGN UP";
            this.btnConfirm.UseVisualStyleBackColor = false;
            // 
            // btnAmend
            // 
            this.btnAmend.BackColor = System.Drawing.Color.MediumPurple;
            this.btnAmend.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAmend.FlatAppearance.BorderSize = 5;
            this.btnAmend.Font = new System.Drawing.Font("Arial Rounded MT Bold", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAmend.Location = new System.Drawing.Point(53, 620);
            this.btnAmend.Margin = new System.Windows.Forms.Padding(4);
            this.btnAmend.Name = "btnAmend";
            this.btnAmend.Size = new System.Drawing.Size(267, 60);
            this.btnAmend.TabIndex = 9;
            this.btnAmend.Text = "AMEND";
            this.btnAmend.UseVisualStyleBackColor = false;
            // 
            // Confirmation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlText;
            this.ClientSize = new System.Drawing.Size(1045, 690);
            this.Controls.Add(this.btnWelcome_Exit);
            this.Controls.Add(this.btnConfirm);
            this.Controls.Add(this.btnAmend);
            this.Controls.Add(this.dataGridView1);
            this.ForeColor = System.Drawing.SystemColors.Control;
            this.Name = "Confirmation";
            this.Text = "MEMBERSHIP SUMMARY";
            this.Load += new System.EventHandler(this.Confirmation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.membersBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitFusionDBv2DataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.membersBindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fitFusionConnectionv2DataSet)).EndInit();
            this.ResumeLayout(false);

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
    }
}