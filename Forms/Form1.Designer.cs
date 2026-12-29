using MilitaryAirfieldApp.Repositories;

namespace MilitaryAirfieldApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            Pilots = new TabPage();
            panelForAddPilot = new Panel();
            txtEducation = new TextBox();
            txtPhone = new TextBox();
            txtAddress = new TextBox();
            txtRankName = new TextBox();
            txtFullName = new TextBox();
            butSaveNewPilot = new Button();
            butCancelNewPilot = new Button();
            searchPilot = new GroupBox();
            butSearchPilotByRank = new Button();
            butSearchPilotByFullName = new Button();
            butResetSearchPilot = new Button();
            butSearchPilot = new Button();
            textBoxRank = new TextBox();
            textBoxFullName = new TextBox();
            labelSearcheByFullName = new Label();
            labelSearchByRank = new Label();
            butDeletePilot = new Button();
            butUpdatePilot = new Button();
            butAddPilot = new Button();
            dataGridViewPilots = new DataGridView();
            Aircrafts = new TabPage();
            groupBox1 = new GroupBox();
            radioButton1 = new RadioButton();
            rBtnMaxSpeed = new RadioButton();
            rBtnTakeOffWeight = new RadioButton();
            rBtnModel = new RadioButton();
            rBtnNumber = new RadioButton();
            panelForAddAircraft = new Panel();
            txtMaxSpeed = new TextBox();
            txtTakeoffWeight = new TextBox();
            txtAircraftModel = new TextBox();
            txtAircraftNumber = new TextBox();
            butSaveAircraft = new Button();
            butCancelForAircraft = new Button();
            searchAircraft = new GroupBox();
            butResetSearchAircraft = new Button();
            butSearchAircraft = new Button();
            textBoxModel = new TextBox();
            labelSearchByModel = new Label();
            butDeleteAircraft = new Button();
            butUpdateAircraft = new Button();
            butAddAircraft = new Button();
            dataGridViewAircrafts = new DataGridView();
            Flights = new TabPage();
            textBoxHours = new TextBox();
            label2 = new Label();
            label1 = new Label();
            btnAircraftByFlight = new Button();
            btnPilotsFlewOnTheDate = new Button();
            panelForAddFlight = new Panel();
            dateTimePickerFlight = new DateTimePicker();
            comboBoxAircraftForAdd = new ComboBox();
            comboBoxPilotForAdd = new ComboBox();
            txtFlightTime = new TextBox();
            txtFlightNumber = new TextBox();
            butSaveFlight = new Button();
            butCancelForFlight = new Button();
            searchFlight = new GroupBox();
            btnResetSearchFlight = new Button();
            butSearchFlight = new Button();
            labelDate = new Label();
            date = new DateTimePicker();
            butDeleteFlight = new Button();
            butUpdateFlight = new Button();
            butAddFlight = new Button();
            dataGridViewFlights = new DataGridView();
            QueriesAndReports = new TabPage();
            datePickerReport = new DateTimePicker();
            butReportPilotFlights = new Button();
            butReportFlightsDate = new Button();
            butReportPilots = new Button();
            tabControl1.SuspendLayout();
            Pilots.SuspendLayout();
            panelForAddPilot.SuspendLayout();
            searchPilot.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPilots).BeginInit();
            Aircrafts.SuspendLayout();
            groupBox1.SuspendLayout();
            panelForAddAircraft.SuspendLayout();
            searchAircraft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAircrafts).BeginInit();
            Flights.SuspendLayout();
            panelForAddFlight.SuspendLayout();
            searchFlight.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFlights).BeginInit();
            QueriesAndReports.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(Pilots);
            tabControl1.Controls.Add(Aircrafts);
            tabControl1.Controls.Add(Flights);
            tabControl1.Controls.Add(QueriesAndReports);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(960, 587);
            tabControl1.TabIndex = 0;
            // 
            // Pilots
            // 
            Pilots.Controls.Add(panelForAddPilot);
            Pilots.Controls.Add(searchPilot);
            Pilots.Controls.Add(butDeletePilot);
            Pilots.Controls.Add(butUpdatePilot);
            Pilots.Controls.Add(butAddPilot);
            Pilots.Controls.Add(dataGridViewPilots);
            Pilots.Location = new Point(4, 24);
            Pilots.Name = "Pilots";
            Pilots.Padding = new Padding(3);
            Pilots.Size = new Size(952, 559);
            Pilots.TabIndex = 0;
            Pilots.Text = "Пилоты";
            Pilots.UseVisualStyleBackColor = true;
            // 
            // panelForAddPilot
            // 
            panelForAddPilot.Controls.Add(txtEducation);
            panelForAddPilot.Controls.Add(txtPhone);
            panelForAddPilot.Controls.Add(txtAddress);
            panelForAddPilot.Controls.Add(txtRankName);
            panelForAddPilot.Controls.Add(txtFullName);
            panelForAddPilot.Controls.Add(butSaveNewPilot);
            panelForAddPilot.Controls.Add(butCancelNewPilot);
            panelForAddPilot.Location = new Point(18, 462);
            panelForAddPilot.Name = "panelForAddPilot";
            panelForAddPilot.Size = new Size(915, 170);
            panelForAddPilot.TabIndex = 8;
            panelForAddPilot.Visible = false;
            // 
            // txtEducation
            // 
            txtEducation.Location = new Point(718, 12);
            txtEducation.Name = "txtEducation";
            txtEducation.Size = new Size(194, 23);
            txtEducation.TabIndex = 6;
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(563, 12);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(149, 23);
            txtPhone.TabIndex = 5;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(390, 12);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(167, 23);
            txtAddress.TabIndex = 4;
            // 
            // txtRankName
            // 
            txtRankName.Location = new Point(252, 12);
            txtRankName.Name = "txtRankName";
            txtRankName.Size = new Size(132, 23);
            txtRankName.TabIndex = 3;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(6, 12);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(240, 23);
            txtFullName.TabIndex = 2;
            // 
            // butSaveNewPilot
            // 
            butSaveNewPilot.Location = new Point(739, 41);
            butSaveNewPilot.Name = "butSaveNewPilot";
            butSaveNewPilot.Size = new Size(170, 41);
            butSaveNewPilot.TabIndex = 1;
            butSaveNewPilot.Text = "Сохранить";
            butSaveNewPilot.UseVisualStyleBackColor = true;
            butSaveNewPilot.Click += butSaveNewPilot_Click;
            // 
            // butCancelNewPilot
            // 
            butCancelNewPilot.Location = new Point(609, 41);
            butCancelNewPilot.Name = "butCancelNewPilot";
            butCancelNewPilot.Size = new Size(124, 41);
            butCancelNewPilot.TabIndex = 0;
            butCancelNewPilot.Text = "Отмена";
            butCancelNewPilot.UseVisualStyleBackColor = true;
            butCancelNewPilot.Click += butCancelNewPilot_Click;
            // 
            // searchPilot
            // 
            searchPilot.Controls.Add(butSearchPilotByRank);
            searchPilot.Controls.Add(butSearchPilotByFullName);
            searchPilot.Controls.Add(butResetSearchPilot);
            searchPilot.Controls.Add(butSearchPilot);
            searchPilot.Controls.Add(textBoxRank);
            searchPilot.Controls.Add(textBoxFullName);
            searchPilot.Controls.Add(labelSearcheByFullName);
            searchPilot.Controls.Add(labelSearchByRank);
            searchPilot.Location = new Point(273, 14);
            searchPilot.Name = "searchPilot";
            searchPilot.Size = new Size(660, 157);
            searchPilot.TabIndex = 6;
            searchPilot.TabStop = false;
            searchPilot.Text = "Поиск";
            // 
            // butSearchPilotByRank
            // 
            butSearchPilotByRank.Location = new Point(407, 61);
            butSearchPilotByRank.Name = "butSearchPilotByRank";
            butSearchPilotByRank.Size = new Size(247, 31);
            butSearchPilotByRank.TabIndex = 11;
            butSearchPilotByRank.Text = "Поиск по должности";
            butSearchPilotByRank.UseVisualStyleBackColor = true;
            butSearchPilotByRank.Click += butSearchPilotByRank_Click;
            // 
            // butSearchPilotByFullName
            // 
            butSearchPilotByFullName.Location = new Point(407, 16);
            butSearchPilotByFullName.Name = "butSearchPilotByFullName";
            butSearchPilotByFullName.Size = new Size(247, 31);
            butSearchPilotByFullName.TabIndex = 10;
            butSearchPilotByFullName.Text = "Поиск по ФИО";
            butSearchPilotByFullName.UseVisualStyleBackColor = true;
            butSearchPilotByFullName.Click += butSearchPilotByFullName_Click;
            // 
            // butResetSearchPilot
            // 
            butResetSearchPilot.Location = new Point(261, 98);
            butResetSearchPilot.Name = "butResetSearchPilot";
            butResetSearchPilot.Size = new Size(140, 48);
            butResetSearchPilot.TabIndex = 9;
            butResetSearchPilot.Text = "Отменить поиск";
            butResetSearchPilot.UseVisualStyleBackColor = true;
            butResetSearchPilot.Click += butResetSearchPilot_Click;
            // 
            // butSearchPilot
            // 
            butSearchPilot.Location = new Point(407, 98);
            butSearchPilot.Name = "butSearchPilot";
            butSearchPilot.Size = new Size(247, 48);
            butSearchPilot.TabIndex = 8;
            butSearchPilot.Text = "Глобальный поиск";
            butSearchPilot.UseVisualStyleBackColor = true;
            butSearchPilot.Click += butSearchPilot_Click;
            // 
            // textBoxRank
            // 
            textBoxRank.Location = new Point(116, 69);
            textBoxRank.Name = "textBoxRank";
            textBoxRank.Size = new Size(285, 23);
            textBoxRank.TabIndex = 7;
            // 
            // textBoxFullName
            // 
            textBoxFullName.Location = new Point(116, 24);
            textBoxFullName.Name = "textBoxFullName";
            textBoxFullName.Size = new Size(285, 23);
            textBoxFullName.TabIndex = 6;
            // 
            // labelSearcheByFullName
            // 
            labelSearcheByFullName.AutoSize = true;
            labelSearcheByFullName.Location = new Point(16, 32);
            labelSearcheByFullName.Name = "labelSearcheByFullName";
            labelSearcheByFullName.Size = new Size(34, 15);
            labelSearcheByFullName.TabIndex = 4;
            labelSearcheByFullName.Text = "ФИО";
            // 
            // labelSearchByRank
            // 
            labelSearchByRank.AutoSize = true;
            labelSearchByRank.Location = new Point(16, 77);
            labelSearchByRank.Name = "labelSearchByRank";
            labelSearchByRank.Size = new Size(69, 15);
            labelSearchByRank.TabIndex = 5;
            labelSearchByRank.Text = "Должность";
            // 
            // butDeletePilot
            // 
            butDeletePilot.Location = new Point(18, 168);
            butDeletePilot.Name = "butDeletePilot";
            butDeletePilot.Size = new Size(221, 50);
            butDeletePilot.TabIndex = 3;
            butDeletePilot.Text = "Удаление";
            butDeletePilot.UseVisualStyleBackColor = true;
            butDeletePilot.Click += butDeletePilot_Click;
            // 
            // butUpdatePilot
            // 
            butUpdatePilot.Location = new Point(18, 83);
            butUpdatePilot.Name = "butUpdatePilot";
            butUpdatePilot.Size = new Size(221, 63);
            butUpdatePilot.TabIndex = 2;
            butUpdatePilot.Text = "Изменение";
            butUpdatePilot.UseVisualStyleBackColor = true;
            butUpdatePilot.Click += butUpdatePilot_Click;
            // 
            // butAddPilot
            // 
            butAddPilot.Location = new Point(18, 14);
            butAddPilot.Name = "butAddPilot";
            butAddPilot.Size = new Size(221, 63);
            butAddPilot.TabIndex = 1;
            butAddPilot.Text = "Добавление";
            butAddPilot.UseVisualStyleBackColor = true;
            butAddPilot.Click += butAddPilot_Click;
            // 
            // dataGridViewPilots
            // 
            dataGridViewPilots.AllowUserToAddRows = false;
            dataGridViewPilots.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewPilots.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewPilots.Location = new Point(18, 245);
            dataGridViewPilots.MultiSelect = false;
            dataGridViewPilots.Name = "dataGridViewPilots";
            dataGridViewPilots.ReadOnly = true;
            dataGridViewPilots.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewPilots.Size = new Size(915, 308);
            dataGridViewPilots.TabIndex = 7;
            // 
            // Aircrafts
            // 
            Aircrafts.Controls.Add(groupBox1);
            Aircrafts.Controls.Add(panelForAddAircraft);
            Aircrafts.Controls.Add(searchAircraft);
            Aircrafts.Controls.Add(butDeleteAircraft);
            Aircrafts.Controls.Add(butUpdateAircraft);
            Aircrafts.Controls.Add(butAddAircraft);
            Aircrafts.Controls.Add(dataGridViewAircrafts);
            Aircrafts.Location = new Point(4, 24);
            Aircrafts.Name = "Aircrafts";
            Aircrafts.Padding = new Padding(3);
            Aircrafts.Size = new Size(952, 559);
            Aircrafts.TabIndex = 1;
            Aircrafts.Text = "Самолёты";
            Aircrafts.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Controls.Add(rBtnMaxSpeed);
            groupBox1.Controls.Add(rBtnTakeOffWeight);
            groupBox1.Controls.Add(rBtnModel);
            groupBox1.Controls.Add(rBtnNumber);
            groupBox1.Location = new Point(273, 123);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(547, 95);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Сортировка";
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Checked = true;
            radioButton1.Location = new Point(319, 22);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(111, 19);
            radioButton1.TabIndex = 4;
            radioButton1.TabStop = true;
            radioButton1.Text = "Без сортировки";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // rBtnMaxSpeed
            // 
            rBtnMaxSpeed.AutoSize = true;
            rBtnMaxSpeed.Location = new Point(127, 61);
            rBtnMaxSpeed.Name = "rBtnMaxSpeed";
            rBtnMaxSpeed.Size = new Size(181, 19);
            rBtnMaxSpeed.TabIndex = 3;
            rBtnMaxSpeed.Text = "По максимальной скорости";
            rBtnMaxSpeed.UseVisualStyleBackColor = true;
            rBtnMaxSpeed.CheckedChanged += rBtnMaxSpeed_CheckedChanged;
            // 
            // rBtnTakeOffWeight
            // 
            rBtnTakeOffWeight.AutoSize = true;
            rBtnTakeOffWeight.Location = new Point(127, 22);
            rBtnTakeOffWeight.Name = "rBtnTakeOffWeight";
            rBtnTakeOffWeight.Size = new Size(149, 19);
            rBtnTakeOffWeight.TabIndex = 2;
            rBtnTakeOffWeight.Text = "По Грузоподъёмности";
            rBtnTakeOffWeight.UseVisualStyleBackColor = true;
            rBtnTakeOffWeight.CheckedChanged += rBtnTakeOffWeight_CheckedChanged;
            // 
            // rBtnModel
            // 
            rBtnModel.AutoSize = true;
            rBtnModel.Location = new Point(16, 61);
            rBtnModel.Name = "rBtnModel";
            rBtnModel.Size = new Size(85, 19);
            rBtnModel.TabIndex = 1;
            rBtnModel.Text = "По моделе";
            rBtnModel.UseVisualStyleBackColor = true;
            rBtnModel.CheckedChanged += rBtnModel_CheckedChanged;
            // 
            // rBtnNumber
            // 
            rBtnNumber.AutoSize = true;
            rBtnNumber.Location = new Point(16, 22);
            rBtnNumber.Name = "rBtnNumber";
            rBtnNumber.Size = new Size(86, 19);
            rBtnNumber.TabIndex = 0;
            rBtnNumber.Text = "По номеру";
            rBtnNumber.UseVisualStyleBackColor = true;
            rBtnNumber.CheckedChanged += rBtnNumber_CheckedChanged;
            // 
            // panelForAddAircraft
            // 
            panelForAddAircraft.Controls.Add(txtMaxSpeed);
            panelForAddAircraft.Controls.Add(txtTakeoffWeight);
            panelForAddAircraft.Controls.Add(txtAircraftModel);
            panelForAddAircraft.Controls.Add(txtAircraftNumber);
            panelForAddAircraft.Controls.Add(butSaveAircraft);
            panelForAddAircraft.Controls.Add(butCancelForAircraft);
            panelForAddAircraft.Location = new Point(18, 462);
            panelForAddAircraft.Name = "panelForAddAircraft";
            panelForAddAircraft.Size = new Size(916, 91);
            panelForAddAircraft.TabIndex = 13;
            panelForAddAircraft.Visible = false;
            // 
            // txtMaxSpeed
            // 
            txtMaxSpeed.Location = new Point(717, 12);
            txtMaxSpeed.Name = "txtMaxSpeed";
            txtMaxSpeed.Size = new Size(191, 23);
            txtMaxSpeed.TabIndex = 5;
            // 
            // txtTakeoffWeight
            // 
            txtTakeoffWeight.Location = new Point(488, 12);
            txtTakeoffWeight.Name = "txtTakeoffWeight";
            txtTakeoffWeight.Size = new Size(223, 23);
            txtTakeoffWeight.TabIndex = 4;
            // 
            // txtAircraftModel
            // 
            txtAircraftModel.Location = new Point(252, 12);
            txtAircraftModel.Name = "txtAircraftModel";
            txtAircraftModel.Size = new Size(230, 23);
            txtAircraftModel.TabIndex = 3;
            // 
            // txtAircraftNumber
            // 
            txtAircraftNumber.Location = new Point(6, 12);
            txtAircraftNumber.Name = "txtAircraftNumber";
            txtAircraftNumber.Size = new Size(240, 23);
            txtAircraftNumber.TabIndex = 2;
            // 
            // butSaveAircraft
            // 
            butSaveAircraft.Location = new Point(739, 41);
            butSaveAircraft.Name = "butSaveAircraft";
            butSaveAircraft.Size = new Size(170, 41);
            butSaveAircraft.TabIndex = 1;
            butSaveAircraft.Text = "Сохранить";
            butSaveAircraft.UseVisualStyleBackColor = true;
            butSaveAircraft.Click += butSaveAircraft_Click;
            // 
            // butCancelForAircraft
            // 
            butCancelForAircraft.Location = new Point(609, 41);
            butCancelForAircraft.Name = "butCancelForAircraft";
            butCancelForAircraft.Size = new Size(124, 41);
            butCancelForAircraft.TabIndex = 0;
            butCancelForAircraft.Text = "Отмена";
            butCancelForAircraft.UseVisualStyleBackColor = true;
            butCancelForAircraft.Click += butCancelForAircraft_Click;
            // 
            // searchAircraft
            // 
            searchAircraft.Controls.Add(butResetSearchAircraft);
            searchAircraft.Controls.Add(butSearchAircraft);
            searchAircraft.Controls.Add(textBoxModel);
            searchAircraft.Controls.Add(labelSearchByModel);
            searchAircraft.Location = new Point(273, 14);
            searchAircraft.Name = "searchAircraft";
            searchAircraft.Size = new Size(660, 103);
            searchAircraft.TabIndex = 11;
            searchAircraft.TabStop = false;
            searchAircraft.Text = "Поиск";
            // 
            // butResetSearchAircraft
            // 
            butResetSearchAircraft.Location = new Point(261, 45);
            butResetSearchAircraft.Name = "butResetSearchAircraft";
            butResetSearchAircraft.Size = new Size(140, 48);
            butResetSearchAircraft.TabIndex = 11;
            butResetSearchAircraft.Text = "Отменить поиск";
            butResetSearchAircraft.UseVisualStyleBackColor = true;
            butResetSearchAircraft.Click += butResetSearchAircraft_Click;
            // 
            // butSearchAircraft
            // 
            butSearchAircraft.Location = new Point(407, 45);
            butSearchAircraft.Name = "butSearchAircraft";
            butSearchAircraft.Size = new Size(247, 48);
            butSearchAircraft.TabIndex = 10;
            butSearchAircraft.Text = "Поиск";
            butSearchAircraft.UseVisualStyleBackColor = true;
            butSearchAircraft.Click += butSearchAircraft_Click;
            // 
            // textBoxModel
            // 
            textBoxModel.Location = new Point(127, 16);
            textBoxModel.Name = "textBoxModel";
            textBoxModel.Size = new Size(527, 23);
            textBoxModel.TabIndex = 6;
            // 
            // labelSearchByModel
            // 
            labelSearchByModel.AutoSize = true;
            labelSearchByModel.Location = new Point(16, 24);
            labelSearchByModel.Name = "labelSearchByModel";
            labelSearchByModel.Size = new Size(105, 15);
            labelSearchByModel.TabIndex = 4;
            labelSearchByModel.Text = "Модель самолёта";
            // 
            // butDeleteAircraft
            // 
            butDeleteAircraft.Location = new Point(18, 168);
            butDeleteAircraft.Name = "butDeleteAircraft";
            butDeleteAircraft.Size = new Size(221, 50);
            butDeleteAircraft.TabIndex = 10;
            butDeleteAircraft.Text = "Удаление";
            butDeleteAircraft.UseVisualStyleBackColor = true;
            butDeleteAircraft.Click += butDeleteAircraft_Click;
            // 
            // butUpdateAircraft
            // 
            butUpdateAircraft.Location = new Point(18, 83);
            butUpdateAircraft.Name = "butUpdateAircraft";
            butUpdateAircraft.Size = new Size(221, 63);
            butUpdateAircraft.TabIndex = 9;
            butUpdateAircraft.Text = "Изменение";
            butUpdateAircraft.UseVisualStyleBackColor = true;
            butUpdateAircraft.Click += butUpdateAircraft_Click;
            // 
            // butAddAircraft
            // 
            butAddAircraft.Location = new Point(18, 14);
            butAddAircraft.Name = "butAddAircraft";
            butAddAircraft.Size = new Size(221, 63);
            butAddAircraft.TabIndex = 8;
            butAddAircraft.Text = "Добавление";
            butAddAircraft.UseVisualStyleBackColor = true;
            butAddAircraft.Click += butAddAircraft_Click;
            // 
            // dataGridViewAircrafts
            // 
            dataGridViewAircrafts.AllowUserToAddRows = false;
            dataGridViewAircrafts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewAircrafts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAircrafts.Location = new Point(18, 245);
            dataGridViewAircrafts.MultiSelect = false;
            dataGridViewAircrafts.Name = "dataGridViewAircrafts";
            dataGridViewAircrafts.ReadOnly = true;
            dataGridViewAircrafts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewAircrafts.Size = new Size(915, 308);
            dataGridViewAircrafts.TabIndex = 12;
            // 
            // Flights
            // 
            Flights.Controls.Add(textBoxHours);
            Flights.Controls.Add(label2);
            Flights.Controls.Add(label1);
            Flights.Controls.Add(btnAircraftByFlight);
            Flights.Controls.Add(btnPilotsFlewOnTheDate);
            Flights.Controls.Add(panelForAddFlight);
            Flights.Controls.Add(searchFlight);
            Flights.Controls.Add(butDeleteFlight);
            Flights.Controls.Add(butUpdateFlight);
            Flights.Controls.Add(butAddFlight);
            Flights.Controls.Add(dataGridViewFlights);
            Flights.Location = new Point(4, 24);
            Flights.Name = "Flights";
            Flights.Size = new Size(952, 559);
            Flights.TabIndex = 2;
            Flights.Text = "Вылеты";
            Flights.UseVisualStyleBackColor = true;
            // 
            // textBoxHours
            // 
            textBoxHours.Location = new Point(500, 168);
            textBoxHours.Name = "textBoxHours";
            textBoxHours.Size = new Size(137, 23);
            textBoxHours.TabIndex = 19;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(500, 83);
            label2.Name = "label2";
            label2.Size = new Size(407, 15);
            label2.TabIndex = 18;
            label2.Text = "Дата вылетов для списка пилотов будет взята с даты для поиска полётов";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(500, 152);
            label1.Name = "label1";
            label1.Size = new Size(290, 15);
            label1.TabIndex = 17;
            label1.Text = "Минимальное время полёта для списка самолётов";
            // 
            // btnAircraftByFlight
            // 
            btnAircraftByFlight.Location = new Point(273, 152);
            btnAircraftByFlight.Name = "btnAircraftByFlight";
            btnAircraftByFlight.Size = new Size(221, 63);
            btnAircraftByFlight.TabIndex = 16;
            btnAircraftByFlight.Text = "Вывести список самолётов";
            btnAircraftByFlight.UseVisualStyleBackColor = true;
            btnAircraftByFlight.Click += btnAircraftByFlight_Click;
            // 
            // btnPilotsFlewOnTheDate
            // 
            btnPilotsFlewOnTheDate.Location = new Point(273, 83);
            btnPilotsFlewOnTheDate.Name = "btnPilotsFlewOnTheDate";
            btnPilotsFlewOnTheDate.Size = new Size(221, 63);
            btnPilotsFlewOnTheDate.TabIndex = 15;
            btnPilotsFlewOnTheDate.Text = "Вывести список пилотов";
            btnPilotsFlewOnTheDate.UseVisualStyleBackColor = true;
            btnPilotsFlewOnTheDate.Click += btnPilotsFlewOnTheDate_Click;
            // 
            // panelForAddFlight
            // 
            panelForAddFlight.Controls.Add(dateTimePickerFlight);
            panelForAddFlight.Controls.Add(comboBoxAircraftForAdd);
            panelForAddFlight.Controls.Add(comboBoxPilotForAdd);
            panelForAddFlight.Controls.Add(txtFlightTime);
            panelForAddFlight.Controls.Add(txtFlightNumber);
            panelForAddFlight.Controls.Add(butSaveFlight);
            panelForAddFlight.Controls.Add(butCancelForFlight);
            panelForAddFlight.Location = new Point(18, 462);
            panelForAddFlight.Name = "panelForAddFlight";
            panelForAddFlight.Size = new Size(915, 173);
            panelForAddFlight.TabIndex = 14;
            panelForAddFlight.Visible = false;
            // 
            // dateTimePickerFlight
            // 
            dateTimePickerFlight.Location = new Point(520, 12);
            dateTimePickerFlight.Name = "dateTimePickerFlight";
            dateTimePickerFlight.Size = new Size(200, 23);
            dateTimePickerFlight.TabIndex = 8;
            // 
            // comboBoxAircraftForAdd
            // 
            comboBoxAircraftForAdd.FormattingEnabled = true;
            comboBoxAircraftForAdd.Location = new Point(358, 12);
            comboBoxAircraftForAdd.Name = "comboBoxAircraftForAdd";
            comboBoxAircraftForAdd.Size = new Size(156, 23);
            comboBoxAircraftForAdd.TabIndex = 7;
            // 
            // comboBoxPilotForAdd
            // 
            comboBoxPilotForAdd.FormattingEnabled = true;
            comboBoxPilotForAdd.Location = new Point(152, 12);
            comboBoxPilotForAdd.Name = "comboBoxPilotForAdd";
            comboBoxPilotForAdd.Size = new Size(200, 23);
            comboBoxPilotForAdd.TabIndex = 6;
            // 
            // txtFlightTime
            // 
            txtFlightTime.Location = new Point(726, 12);
            txtFlightTime.Name = "txtFlightTime";
            txtFlightTime.Size = new Size(182, 23);
            txtFlightTime.TabIndex = 5;
            // 
            // txtFlightNumber
            // 
            txtFlightNumber.Location = new Point(6, 12);
            txtFlightNumber.Name = "txtFlightNumber";
            txtFlightNumber.Size = new Size(140, 23);
            txtFlightNumber.TabIndex = 2;
            // 
            // butSaveFlight
            // 
            butSaveFlight.Location = new Point(739, 41);
            butSaveFlight.Name = "butSaveFlight";
            butSaveFlight.Size = new Size(170, 41);
            butSaveFlight.TabIndex = 1;
            butSaveFlight.Text = "Сохранить";
            butSaveFlight.UseVisualStyleBackColor = true;
            butSaveFlight.Click += butSaveFlight_Click;
            // 
            // butCancelForFlight
            // 
            butCancelForFlight.Location = new Point(609, 41);
            butCancelForFlight.Name = "butCancelForFlight";
            butCancelForFlight.Size = new Size(124, 41);
            butCancelForFlight.TabIndex = 0;
            butCancelForFlight.Text = "Отмена";
            butCancelForFlight.UseVisualStyleBackColor = true;
            butCancelForFlight.Click += butCancelForFlight_Click;
            // 
            // searchFlight
            // 
            searchFlight.Controls.Add(btnResetSearchFlight);
            searchFlight.Controls.Add(butSearchFlight);
            searchFlight.Controls.Add(labelDate);
            searchFlight.Controls.Add(date);
            searchFlight.Location = new Point(273, 14);
            searchFlight.Name = "searchFlight";
            searchFlight.Size = new Size(660, 63);
            searchFlight.TabIndex = 11;
            searchFlight.TabStop = false;
            searchFlight.Text = "Поиск";
            // 
            // btnResetSearchFlight
            // 
            btnResetSearchFlight.Location = new Point(525, 16);
            btnResetSearchFlight.Name = "btnResetSearchFlight";
            btnResetSearchFlight.Size = new Size(128, 30);
            btnResetSearchFlight.TabIndex = 17;
            btnResetSearchFlight.Text = "Отмена";
            btnResetSearchFlight.UseVisualStyleBackColor = true;
            btnResetSearchFlight.Click += btnResetSearchFlight_Click;
            // 
            // butSearchFlight
            // 
            butSearchFlight.Location = new Point(322, 16);
            butSearchFlight.Name = "butSearchFlight";
            butSearchFlight.Size = new Size(197, 30);
            butSearchFlight.TabIndex = 16;
            butSearchFlight.Text = "Поиск";
            butSearchFlight.UseVisualStyleBackColor = true;
            butSearchFlight.Click += butSearchFlight_Click;
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(16, 24);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(32, 15);
            labelDate.TabIndex = 12;
            labelDate.Text = "Дата";
            // 
            // date
            // 
            date.Location = new Point(54, 22);
            date.Name = "date";
            date.Size = new Size(236, 23);
            date.TabIndex = 8;
            // 
            // butDeleteFlight
            // 
            butDeleteFlight.Location = new Point(18, 168);
            butDeleteFlight.Name = "butDeleteFlight";
            butDeleteFlight.Size = new Size(221, 50);
            butDeleteFlight.TabIndex = 10;
            butDeleteFlight.Text = "Удаление";
            butDeleteFlight.UseVisualStyleBackColor = true;
            butDeleteFlight.Click += butDeleteFlight_Click;
            // 
            // butUpdateFlight
            // 
            butUpdateFlight.Location = new Point(18, 83);
            butUpdateFlight.Name = "butUpdateFlight";
            butUpdateFlight.Size = new Size(221, 63);
            butUpdateFlight.TabIndex = 9;
            butUpdateFlight.Text = "Изменение";
            butUpdateFlight.UseVisualStyleBackColor = true;
            butUpdateFlight.Click += butUpdateFlight_Click;
            // 
            // butAddFlight
            // 
            butAddFlight.Location = new Point(18, 14);
            butAddFlight.Name = "butAddFlight";
            butAddFlight.Size = new Size(221, 63);
            butAddFlight.TabIndex = 8;
            butAddFlight.Text = "Добавление";
            butAddFlight.UseVisualStyleBackColor = true;
            butAddFlight.Click += butAddFlight_Click;
            // 
            // dataGridViewFlights
            // 
            dataGridViewFlights.AllowUserToAddRows = false;
            dataGridViewFlights.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewFlights.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewFlights.Location = new Point(18, 245);
            dataGridViewFlights.MultiSelect = false;
            dataGridViewFlights.Name = "dataGridViewFlights";
            dataGridViewFlights.ReadOnly = true;
            dataGridViewFlights.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewFlights.Size = new Size(915, 311);
            dataGridViewFlights.TabIndex = 12;
            // 
            // QueriesAndReports
            // 
            QueriesAndReports.Controls.Add(datePickerReport);
            QueriesAndReports.Controls.Add(butReportPilotFlights);
            QueriesAndReports.Controls.Add(butReportFlightsDate);
            QueriesAndReports.Controls.Add(butReportPilots);
            QueriesAndReports.Location = new Point(4, 24);
            QueriesAndReports.Name = "QueriesAndReports";
            QueriesAndReports.Size = new Size(952, 559);
            QueriesAndReports.TabIndex = 3;
            QueriesAndReports.Text = "Запросы и отчёты";
            QueriesAndReports.UseVisualStyleBackColor = true;
            // 
            // datePickerReport
            // 
            datePickerReport.Location = new Point(26, 144);
            datePickerReport.Name = "datePickerReport";
            datePickerReport.Size = new Size(200, 23);
            datePickerReport.TabIndex = 3;
            // 
            // butReportPilotFlights
            // 
            butReportPilotFlights.Location = new Point(13, 197);
            butReportPilotFlights.Name = "butReportPilotFlights";
            butReportPilotFlights.Size = new Size(227, 47);
            butReportPilotFlights.TabIndex = 2;
            butReportPilotFlights.Text = "Сформировать отчёт 3";
            butReportPilotFlights.UseVisualStyleBackColor = true;
            butReportPilotFlights.Click += butReportPilotFlights_Click;
            // 
            // butReportFlightsDate
            // 
            butReportFlightsDate.Location = new Point(13, 91);
            butReportFlightsDate.Name = "butReportFlightsDate";
            butReportFlightsDate.Size = new Size(227, 47);
            butReportFlightsDate.TabIndex = 1;
            butReportFlightsDate.Text = "Сформировать отчёт 2";
            butReportFlightsDate.UseVisualStyleBackColor = true;
            butReportFlightsDate.Click += butReportFlightsDate_Click;
            // 
            // butReportPilots
            // 
            butReportPilots.Location = new Point(13, 13);
            butReportPilots.Name = "butReportPilots";
            butReportPilots.Size = new Size(227, 47);
            butReportPilots.TabIndex = 0;
            butReportPilots.Text = "Сформировать отчёт 1";
            butReportPilots.UseVisualStyleBackColor = true;
            butReportPilots.Click += butReportPilots_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 611);
            Controls.Add(tabControl1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Military Airfield Management";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            Pilots.ResumeLayout(false);
            panelForAddPilot.ResumeLayout(false);
            panelForAddPilot.PerformLayout();
            searchPilot.ResumeLayout(false);
            searchPilot.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewPilots).EndInit();
            Aircrafts.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            panelForAddAircraft.ResumeLayout(false);
            panelForAddAircraft.PerformLayout();
            searchAircraft.ResumeLayout(false);
            searchAircraft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAircrafts).EndInit();
            Flights.ResumeLayout(false);
            Flights.PerformLayout();
            panelForAddFlight.ResumeLayout(false);
            panelForAddFlight.PerformLayout();
            searchFlight.ResumeLayout(false);
            searchFlight.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewFlights).EndInit();
            QueriesAndReports.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage Pilots;
        private TabPage Aircrafts;
        private TabPage Flights;
        private TabPage QueriesAndReports;
        private TableLayoutPanel tablePilots;
        private Label labelSearchByRank;
        private Label labelSearcheByFullName;
        private Button butDeletePilot;
        private Button butUpdatePilot;
        private Button butAddPilot;
        private GroupBox searchPilot;
        private TextBox textBoxRank;
        private TextBox textBoxFullName;
        private GroupBox searchAircraft;
        private TextBox textBoxModel;
        private Label labelSearchByModel;
        private Button butDeleteAircraft;
        private Button butUpdateAircraft;
        private Button butAddAircraft;
        private TableLayoutPanel tableAircrafts;
        private GroupBox searchFlight;
        private Button butDeleteFlight;
        private Button butUpdateFlight;
        private Button butAddFlight;
        private Label labelPeriodBefore;
        private Label labelDate;
        private ComboBox comboBoxAircraft;
        private ComboBox comboBoxPilot;
        private DateTimePicker dateTo;
        private DateTimePicker date;
        private DataGridView dataGridViewPilots;
        private Label labelAircraft;
        private Label labelPilot;
        private DataGridView dataGridViewAircrafts;
        private DataGridView dataGridViewFlights;
        private Button butSearchPilot;
        private Button butResetSearchPilot;
        private Button butResetSearchAircraft;
        private Button butSearchAircraft;
        private Button butResetSearchFlight;
        private Button butSearchFlight;
        private Panel panelForAddPilot;
        private TextBox txtEducation;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private TextBox txtRankName;
        private TextBox txtFullName;
        private Button butSaveNewPilot;
        private Button butCancelNewPilot;
        private Panel panelForAddAircraft;
        private TextBox txtMaxSpeed;
        private TextBox txtTakeoffWeight;
        private TextBox txtAircraftModel;
        private TextBox txtAircraftNumber;
        private Button butSaveAircraft;
        private Button butCancelForAircraft;
        private Panel panelForAddFlight;
        private DateTimePicker dateTimePickerFlight;
        private ComboBox comboBoxAircraftForAdd;
        private ComboBox comboBoxPilotForAdd;
        private TextBox txtFlightTime;
        private TextBox txtFlightNumber;
        private Button butSaveFlight;
        private Button butCancelForFlight;
        private DateTimePicker datePickerReport;
        private Button butReportPilotFlights;
        private Button butReportFlightsDate;
        private Button butReportPilots;
        private Button butSearchPilotByRank;
        private Button butSearchPilotByFullName;
        private GroupBox groupBox1;
        private RadioButton rBtnMaxSpeed;
        private RadioButton rBtnTakeOffWeight;
        private RadioButton rBtnModel;
        private RadioButton rBtnNumber;
        private RadioButton radioButton1;
        private Button btnResetSearchFlight;
        private Button btnPilotsFlewOnTheDate;
        private Button btnAircraftByFlight;
        private Label label2;
        private Label label1;
        private TextBox textBoxHours;
    }
}
