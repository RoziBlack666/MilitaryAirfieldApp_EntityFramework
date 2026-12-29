namespace MilitaryAirfieldApp.Forms
{
    partial class FormListPilots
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
            dataGridViewPilotsByFlightDate = new DataGridView();
            btnHideListPilots = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPilotsByFlightDate).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewPilotsByFlightDate
            // 
            dataGridViewPilotsByFlightDate.AllowUserToAddRows = false;
            dataGridViewPilotsByFlightDate.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPilotsByFlightDate.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPilotsByFlightDate.Location = new Point(10, 60);
            dataGridViewPilotsByFlightDate.MultiSelect = false;
            dataGridViewPilotsByFlightDate.Name = "dataGridViewPilotsByFlightDate";
            dataGridViewPilotsByFlightDate.ReadOnly = true;
            dataGridViewPilotsByFlightDate.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPilotsByFlightDate.Size = new Size(596, 308);
            dataGridViewPilotsByFlightDate.TabIndex = 8;
            // 
            // btnHideListPilots
            // 
            btnHideListPilots.Location = new Point(420, 14);
            btnHideListPilots.Name = "btnHideListPilots";
            btnHideListPilots.Size = new Size(188, 40);
            btnHideListPilots.TabIndex = 9;
            btnHideListPilots.Text = "Скрыть";
            btnHideListPilots.UseVisualStyleBackColor = true;
            btnHideListPilots.Click += btnHideListPilots_Click;
            // 
            // FormListPilots
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 378);
            Controls.Add(btnHideListPilots);
            Controls.Add(dataGridViewPilotsByFlightDate);
            Name = "FormListPilots";
            Text = "Список пилотов";
            ((System.ComponentModel.ISupportInitialize)dataGridViewPilotsByFlightDate).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridViewPilotsByFlightDate;
        private Button btnHideListPilots;
    }
}