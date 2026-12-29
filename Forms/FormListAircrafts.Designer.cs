namespace MilitaryAirfieldApp.Forms
{
    partial class FormListAircrafts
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
            btnHideListPilots = new Button();
            dataGridViewAircraftsByFlightHours = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAircraftsByFlightHours).BeginInit();
            SuspendLayout();
            // 
            // btnHideListPilots
            // 
            btnHideListPilots.Location = new Point(422, 6);
            btnHideListPilots.Name = "btnHideListPilots";
            btnHideListPilots.Size = new Size(188, 40);
            btnHideListPilots.TabIndex = 11;
            btnHideListPilots.Text = "Скрыть";
            btnHideListPilots.UseVisualStyleBackColor = true;
            btnHideListPilots.Click += btnHideListPilots_Click;
            // 
            // dataGridViewAircraftsByFlightHours
            // 
            dataGridViewAircraftsByFlightHours.AllowUserToAddRows = false;
            dataGridViewAircraftsByFlightHours.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAircraftsByFlightHours.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAircraftsByFlightHours.Location = new Point(12, 52);
            dataGridViewAircraftsByFlightHours.MultiSelect = false;
            dataGridViewAircraftsByFlightHours.Name = "dataGridViewAircraftsByFlightHours";
            dataGridViewAircraftsByFlightHours.ReadOnly = true;
            dataGridViewAircraftsByFlightHours.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAircraftsByFlightHours.Size = new Size(596, 308);
            dataGridViewAircraftsByFlightHours.TabIndex = 10;
            // 
            // FormListAircrafts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(618, 369);
            Controls.Add(btnHideListPilots);
            Controls.Add(dataGridViewAircraftsByFlightHours);
            Name = "FormListAircrafts";
            Text = "Список самолётов";
            ((System.ComponentModel.ISupportInitialize)dataGridViewAircraftsByFlightHours).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnHideListPilots;
        private DataGridView dataGridViewAircraftsByFlightHours;
    }
}