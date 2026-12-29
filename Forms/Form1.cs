using MilitaryAirfieldApp.Data;
using MilitaryAirfieldApp.Forms;
using MilitaryAirfieldApp.Models;
using MilitaryAirfieldApp.Repositories;
using MilitaryAirfieldApp.Services;
using System.Data;
using Microsoft.Data.SqlClient;

namespace MilitaryAirfieldApp
{
    public partial class Form1 : Form
    {
        public event EventHandler<List<Pilot>> PilotsReadyForList;
        public event EventHandler<List<Aircraft>> AircraftsByFlightHoursReady;

        private void Form1_Load(object sender, EventArgs e)
        {
            date.Value = DateTime.Today;
        }

        private readonly MilitaryAirfieldContext _context = DbContextFactory.Create();
        private readonly PilotRepository _pilotRepository;
        private readonly AircraftRepository _aircraftRepository;
        private readonly FlightRepository _flightRepository;

        private int? editingPilotId = null;
        private int? editingAircraftId = null;
        private int? editingFlightId = null;

        private int AircraftSortNumber = 0;
        private bool searchWasCompleted = false;

        private readonly WordReportService _wordReportService = new WordReportService();

        public Form1()
        {
            InitializeComponent();

            _pilotRepository = new PilotRepository(_context);
            _aircraftRepository = new AircraftRepository(_context);
            _flightRepository = new FlightRepository(_context);

            LoadPilots();
            LoadAircrafts();
            LoadFlights();
        }

        private void LoadPilots()
        {
            dataGridViewPilots.DataSource = null;
            dataGridViewPilots.DataSource = _pilotRepository.GetAll();

            if (dataGridViewPilots.Columns["PilotID"] != null)
            {
                dataGridViewPilots.Columns["PilotID"].Visible = false;
            }
            if (dataGridViewPilots.Columns["Flights"] != null)
            {
                dataGridViewPilots.Columns["Flights"].Visible = false;
            }
            if (dataGridViewPilots.Columns["Aircrafts"] != null)
            {
                dataGridViewPilots.Columns["Aircrafts"].Visible = false;
            }

            dataGridViewPilots.Columns["FullName"].HeaderText = "ФИО";
            dataGridViewPilots.Columns["RankName"].HeaderText = "Должность";
            dataGridViewPilots.Columns["Address"].HeaderText = "Адрес";
            dataGridViewPilots.Columns["Phone"].HeaderText = "Телефон";
            dataGridViewPilots.Columns["Education"].HeaderText = "Образование";
        }
        private void LoadAircrafts()
        {
            dataGridViewAircrafts.DataSource = null;
            switch (AircraftSortNumber)
            {
                case 0:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAll();
                    break;
                case 1:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAllOrderByNumber();
                    break;
                case 2:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAllOrderByModel();
                    break;
                case 3:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAllOrderByTakeOffWeight();
                    break;
                case 4:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAllOrderByMsxSpeed();
                    break;
            }

            if (dataGridViewAircrafts.Columns["AircraftID"] != null)
            {
                dataGridViewAircrafts.Columns["AircraftID"].Visible = false;
            }
            if (dataGridViewAircrafts.Columns["Flights"] != null)
            {
                dataGridViewAircrafts.Columns["Flights"].Visible = false;
            }
            if (dataGridViewAircrafts.Columns["Pilots"] != null)
            {
                dataGridViewAircrafts.Columns["Pilots"].Visible = false;
            }

            dataGridViewAircrafts.Columns["AircraftNumber"].HeaderText = "Номер самолёта";
            dataGridViewAircrafts.Columns["AircraftModel"].HeaderText = "Модель самолёта";
            dataGridViewAircrafts.Columns["TakeOffWeight"].HeaderText = "Грузоподъёмность";
            dataGridViewAircrafts.Columns["MaxSpeed"].HeaderText = "максимальная скорость";
        }
        private void LoadFlights()
        {
            dataGridViewFlights.DataSource = null;
            dataGridViewFlights.DataSource = _flightRepository.GetAllForDisplay();

            if (dataGridViewFlights.Columns["FlightID"] != null)
            {
                dataGridViewFlights.Columns["FlightID"].Visible = false;
            }
            if (dataGridViewFlights.Columns["Aircraft"] != null)
            {
                dataGridViewFlights.Columns["Aircraft"].Visible = false;
            }
            if (dataGridViewFlights.Columns["Pilot"] != null)
            {
                dataGridViewFlights.Columns["Pilot"].Visible = false;
            }

            dataGridViewFlights.Columns["PilotName"].HeaderText = "ФИО пилота";
            dataGridViewFlights.Columns["AircraftNumber"].HeaderText = "Номер самолёта";
            dataGridViewFlights.Columns["FlightNumber"].HeaderText = "Номер вылета";
            dataGridViewFlights.Columns["FlightDate"].HeaderText = "Дата вылета";
            dataGridViewFlights.Columns["FlightTime"].HeaderText = "Время полёта";
        }

        private void butDeletePilot_Click(object sender, EventArgs e)
        {
            if (dataGridViewPilots.CurrentRow == null)
            {
                MessageBox.Show("Выберите пилота для удаления.");
                return;
            }

            int selectedPilotId = Convert.ToInt32(dataGridViewPilots.CurrentRow.Cells["PilotID"].Value);

            var result = MessageBox.Show("Вы действительно хотите удалить выбранного пилота?", "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _pilotRepository.Delete(selectedPilotId);
                LoadPilots();

                MessageBox.Show("Пилот удалён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Не удалось удалить пилота. Возможно, с ним связаны вылеты.\n\n" + ex.Message,
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void butDeleteAircraft_Click(object sender, EventArgs e)
        {
            if (dataGridViewAircrafts.CurrentRow == null)
            {
                MessageBox.Show("Выберите самолёт для удаления.");
                return;
            }

            int selectedAircraftId = Convert.ToInt32(dataGridViewAircrafts.CurrentRow.Cells["AircraftID"].Value);

            var result = MessageBox.Show("Вы действительно хотите удалить выбранный самолёт?", "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _aircraftRepository.Delete(selectedAircraftId);
                LoadAircrafts();

                MessageBox.Show("Самолёт удалён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Не удалось удалить самолёт. Возможно, с ним связаны вылеты.\n\n" + ex.Message,
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        private void butDeleteFlight_Click(object sender, EventArgs e)
        {
            if (dataGridViewFlights.CurrentRow == null)
            {
                MessageBox.Show("Выберите вылет для удаления.");
                return;
            }

            int selectedFlightId = Convert.ToInt32(dataGridViewFlights.CurrentRow.Cells["FlightID"].Value);

            var result = MessageBox.Show("Вы действительно хотите удалить выбранный вылет?", "Подтверждение удаления",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _flightRepository.Delete(selectedFlightId);
                LoadFlights();

                MessageBox.Show("Вылет удалён.", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
            {
                MessageBox.Show("Не удалось удалить вылет.\n\n" + ex.Message,
                    "Ошибка базы данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void SearchAircraft()
        {
            switch (AircraftSortNumber)
            {
                case 0:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAircraftByModel(textBoxModel.Text);
                    break;
                case 1:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAircraftByModelOrderByNumber(textBoxModel.Text);
                    break;
                case 2:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAircraftByModelOrderByModel(textBoxModel.Text);
                    break;
                case 3:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAircraftByModelOrderByTakeOffWeight(textBoxModel.Text);
                    break;
                case 4:
                    dataGridViewAircrafts.DataSource = _aircraftRepository.GetAircraftByModelOrderByMaxSpeed(textBoxModel.Text);
                    break;
            }
        }
        private void butSearchPilot_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewPilots.DataSource = _pilotRepository.GetPilotsByRankAndFullName(textBoxFullName.Text, textBoxRank.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска пилотов:\n" + ex.Message);
            }
        }
        private void butSearchPilotByFullName_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewPilots.DataSource = _pilotRepository.GetPilotsByFullName(textBoxFullName.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска пилотов:\n" + ex.Message);
            }
        }
        private void butSearchPilotByRank_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewPilots.DataSource = _pilotRepository.GetPilotsByRank(textBoxRank.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска пилотов:\n" + ex.Message);
            }
        }
        private void butSearchAircraft_Click(object sender, EventArgs e)
        {
            try
            {
                SearchAircraft();
                searchWasCompleted = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска самолётов:\n" + ex.Message);
            }
        }
        private void butSearchFlight_Click(object sender, EventArgs e)
        {
            try
            {
                dataGridViewFlights.DataSource = _flightRepository.GetFlightsByDate(date.Value.Date);

                if (dataGridViewFlights.Columns["FlightID"] != null)
                {
                    dataGridViewFlights.Columns["FlightID"].Visible = false;
                }

                dataGridViewFlights.Columns["PilotName"].HeaderText = "ФИО пилота";
                dataGridViewFlights.Columns["AircraftNumber"].HeaderText = "Номер самолёта";
                dataGridViewFlights.Columns["FlightNumber"].HeaderText = "Номер вылета";
                dataGridViewFlights.Columns["FlightDate"].HeaderText = "Дата вылета";
                dataGridViewFlights.Columns["FlightTime"].HeaderText = "Время полёта";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска вылетов:\n" + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void butResetSearchPilot_Click(object sender, EventArgs e)
        {
            textBoxFullName.Clear();
            textBoxRank.Clear();
            LoadPilots();
        }
        private void butResetSearchAircraft_Click(object sender, EventArgs e)
        {
            searchWasCompleted = false;
            textBoxModel.Clear();
            LoadAircrafts();
        }
        private void btnResetSearchFlight_Click(object sender, EventArgs e)
        {
            date.Value = DateTime.Today;

            LoadFlights();
        }


        private void butAddPilot_Click(object sender, EventArgs e)
        {
            editingPilotId = null;

            ClearPilotFields();

            butSaveNewPilot.Text = "Добавить";
            panelForAddPilot.Visible = true;
        }
        private void butSaveNewPilot_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || string.IsNullOrWhiteSpace(txtRankName.Text))
            {
                MessageBox.Show("Заполните ФИО и звание пилота.");
                return;
            }

            Pilot pilot = new Pilot
            {
                PilotID = editingPilotId ?? 0,
                FullName = txtFullName.Text,
                RankName = txtRankName.Text,
                Address = txtAddress.Text,
                Phone = txtPhone.Text,
                Education = txtEducation.Text
            };

            try
            {
                if (editingPilotId == null)
                {
                    _pilotRepository.Add(pilot);
                    MessageBox.Show("Пилот успешно добавлен!");
                }
                else
                {
                    _pilotRepository.Update(pilot);
                    MessageBox.Show("Данные пилота успешно изменены!");
                }

                editingPilotId = null;
                panelForAddPilot.Visible = false;
                butSaveNewPilot.Text = "Добавить";

                ClearPilotFields();
                LoadPilots();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения пилота:\n" + ex.Message);
            }
        }
        private void butCancelNewPilot_Click(object sender, EventArgs e)
        {
            editingPilotId = null;

            panelForAddPilot.Visible = false;
            butSaveNewPilot.Text = "Добавить";

            ClearPilotFields();
        }
        private void ClearPilotFields()
        {
            txtFullName.Clear();
            txtRankName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEducation.Clear();
        }
        private void butUpdatePilot_Click(object sender, EventArgs e)
        {
            if (dataGridViewPilots.CurrentRow == null)
            {
                MessageBox.Show("Выберите пилота для изменения.");
                return;
            }

            Pilot pilot = dataGridViewPilots.CurrentRow.DataBoundItem as Pilot;

            if (pilot == null)
                return;

            editingPilotId = pilot.PilotID;

            txtFullName.Text = pilot.FullName;
            txtRankName.Text = pilot.RankName;
            txtAddress.Text = pilot.Address;
            txtPhone.Text = pilot.Phone;
            txtEducation.Text = pilot.Education;


            panelForAddPilot.Visible = true;

            butSaveNewPilot.Text = "Сохранить изменения";
        }


        private void butAddAircraft_Click(object sender, EventArgs e)
        {
            editingAircraftId = null;

            ClearAircraftFields();

            panelForAddAircraft.Visible = true;
        }
        private void butSaveAircraft_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAircraftNumber.Text) || string.IsNullOrWhiteSpace(txtAircraftModel.Text))
            {
                MessageBox.Show("Заполните номер и модель самолёта.");
                return;
            }

            if (!decimal.TryParse(txtTakeoffWeight.Text, out decimal weight) || !int.TryParse(txtMaxSpeed.Text, out int speed))
            {
                MessageBox.Show("Проверьте правильность массы и скорости.");
                return;
            }

            if (weight <= 0 || speed <= 0)
            {
                MessageBox.Show("Масса и скорость должны быть больше нуля.");
                return;
            }

            Aircraft aircraft = new Aircraft
            {
                AircraftID = editingAircraftId ?? 0,
                AircraftNumber = txtAircraftNumber.Text,
                AircraftModel = txtAircraftModel.Text,
                TakeoffWeight = weight,
                MaxSpeed = speed
            };

            try
            {
                if (editingAircraftId == null)
                {
                    _aircraftRepository.Add(aircraft);
                    MessageBox.Show("Самолёт успешно добавлен!");
                }
                else
                {
                    _aircraftRepository.Update(aircraft);
                    MessageBox.Show("Данные самолёта успешно изменены!");
                }

                editingAircraftId = null;

                panelForAddAircraft.Visible = false;
                butSaveAircraft.Text = "Добавить";

                ClearAircraftFields();

                LoadAircrafts();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения самолёта:\n" + ex.Message);
            }
        }
        private void butCancelForAircraft_Click(object sender, EventArgs e)
        {
            editingAircraftId = null;

            panelForAddAircraft.Visible = false;
            butSaveAircraft.Text = "Добавить";

            ClearAircraftFields();
        }
        private void ClearAircraftFields()
        {
            txtAircraftNumber.Clear();
            txtAircraftModel.Clear();
            txtTakeoffWeight.Clear();
            txtMaxSpeed.Clear();
        }
        private void butUpdateAircraft_Click(object sender, EventArgs e)
        {
            if (dataGridViewAircrafts.CurrentRow == null)
            {
                MessageBox.Show("Выберите самолёт для изменения.");
                return;
            }

            Aircraft aircraft = dataGridViewAircrafts.CurrentRow.DataBoundItem as Aircraft;

            if (aircraft == null)
                return;

            editingAircraftId = aircraft.AircraftID;

            txtAircraftNumber.Text = aircraft.AircraftNumber;
            txtAircraftModel.Text = aircraft.AircraftModel;
            txtTakeoffWeight.Text = aircraft.TakeoffWeight.ToString();
            txtMaxSpeed.Text = aircraft.MaxSpeed.ToString();

            panelForAddAircraft.Visible = true;

            butSaveAircraft.Text = "Сохранить изменения";
        }


        private void butSaveFlight_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFlightNumber.Text))
            {
                MessageBox.Show("Введите номер вылета.");
                return;
            }

            if (comboBoxPilotForAdd.SelectedValue == null || comboBoxAircraftForAdd.SelectedValue == null)
            {
                MessageBox.Show("Выберите пилота и самолёт.");
                return;
            }

            if (!decimal.TryParse(txtFlightTime.Text, out decimal flightTime) ||
                flightTime <= 0)
            {
                MessageBox.Show("Введите корректное время полёта.");
                return;
            }

            Flight flight = new Flight
            {
                FlightID = editingFlightId ?? 0,
                FlightNumber = txtFlightNumber.Text,
                PilotID = Convert.ToInt32(comboBoxPilotForAdd.SelectedValue),
                AircraftID = Convert.ToInt32(comboBoxAircraftForAdd.SelectedValue),
                FlightDate = dateTimePickerFlight.Value,
                FlightTime = flightTime
            };

            try
            {
                if (editingFlightId == null)
                {
                    _flightRepository.Add(flight);
                    MessageBox.Show("Вылет успешно добавлен!");
                }
                else
                {
                    _flightRepository.Update(flight);
                    MessageBox.Show("Данные вылета успешно изменены!");
                }

                editingFlightId = null;

                panelForAddFlight.Visible = false;
                butSaveFlight.Text = "Добавить";

                ClearFlightFields();
                LoadFlights();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка сохранения вылета:\n" + ex.Message);
            }
        }
        private void butAddFlight_Click(object sender, EventArgs e)
        {
            editingFlightId = null;

            ReloadFlightAddCombos();
            ClearFlightFields();

            butSaveFlight.Text = "Добавить";
            panelForAddFlight.Visible = true;
        }
        private void butCancelForFlight_Click(object sender, EventArgs e)
        {
            editingFlightId = null;

            panelForAddFlight.Visible = false;
            butSaveFlight.Text = "Добавить";

            ClearFlightFields();
        }
        private void butUpdateFlight_Click(object sender, EventArgs e)
        {
            if (dataGridViewFlights.CurrentRow == null)
            {
                MessageBox.Show("Выберите вылет для изменения.");
                return;
            }

            int flightId = Convert.ToInt32(
                dataGridViewFlights.CurrentRow.Cells["FlightID"].Value);

            Flight flight = _flightRepository.GetById(flightId);

            if (flight == null)
            {
                MessageBox.Show("Не удалось найти выбранный вылет.");
                return;
            }

            editingFlightId = flight.FlightID;

            txtFlightNumber.Text = flight.FlightNumber;
            txtFlightTime.Text = flight.FlightTime.ToString();
            dateTimePickerFlight.Value = flight.FlightDate;

            ReloadFlightAddCombos();

            comboBoxPilotForAdd.SelectedValue = flight.PilotID;
            comboBoxAircraftForAdd.SelectedValue = flight.AircraftID;

            panelForAddFlight.Visible = true;

            butSaveFlight.Text = "Сохранить изменения";
        }
        private void ReloadFlightAddCombos()
        {
            comboBoxPilotForAdd.DataSource = null;
            comboBoxPilotForAdd.DataSource = _pilotRepository.GetAll();
            comboBoxPilotForAdd.DisplayMember = "FullName";
            comboBoxPilotForAdd.ValueMember = "PilotID";

            comboBoxAircraftForAdd.DataSource = null;
            comboBoxAircraftForAdd.DataSource = _aircraftRepository.GetAll();
            comboBoxAircraftForAdd.DisplayMember = "AircraftNumber";
            comboBoxAircraftForAdd.ValueMember = "AircraftID";
        }
        private void ClearFlightFields()
        {
            txtFlightNumber.Clear();
            txtFlightTime.Clear();

            if (comboBoxPilotForAdd.Items.Count > 0)
                comboBoxPilotForAdd.SelectedIndex = 0;

            if (comboBoxAircraftForAdd.Items.Count > 0)
                comboBoxAircraftForAdd.SelectedIndex = 0;

            dateTimePickerFlight.Value = DateTime.Today;
        }


        private string SelectReportPath(string defaultFileName)
        {
            using SaveFileDialog dialog = new SaveFileDialog();

            dialog.Filter = "Документ Word (*.docx)|*.docx";
            dialog.FileName = defaultFileName;
            dialog.Title = "Сохранение отчёта";

            if (dialog.ShowDialog() == DialogResult.OK)
                return dialog.FileName;

            return null;
        }
        private void butReportPilots_Click(object sender, EventArgs e)
        {
            try
            {
                string path = SelectReportPath("Список пилотов.docx");

                if (path == null)
                    return;

                var pilots = _pilotRepository.GetAll();

                _wordReportService.CreatePilotsReport(pilots, path);

                MessageBox.Show("Отчёт успешно создан!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания отчёта:\n" + ex.Message);
            }
        }
        private void butReportFlightsDate_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime selectedDate = datePickerReport.Value.Date;

                string path = SelectReportPath("Вылеты за " + selectedDate.ToString("dd.MM.yyyy") + ".docx");

                if (path == null)
                    return;

                var flights = _flightRepository.GetFlightsByDateForReport(selectedDate);

                _wordReportService.CreateFlightsByDateReport(flights, selectedDate, path);

                MessageBox.Show("Отчёт успешно создан!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания отчёта:\n" + ex.Message);
            }
        }
        private void butReportPilotFlights_Click(object sender, EventArgs e)
        {
            try
            {
                string path = SelectReportPath("Вылеты по пилотам.docx");

                if (path == null)
                    return;

                DataTable statistics = _flightRepository.GetPilotFlightCounts();

                _wordReportService.CreatePilotFlightCountReport(statistics, path);

                MessageBox.Show("Отчёт успешно создан!", "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка создания отчёта:\n" + ex.Message);
            }
        }



        private void rBtnNumber_CheckedChanged(object sender, EventArgs e)
        {
            AircraftSortNumber = 1;
            updateSort();
        }
        private void rBtnModel_CheckedChanged(object sender, EventArgs e)
        {
            AircraftSortNumber = 2;
            updateSort();
        }
        private void rBtnTakeOffWeight_CheckedChanged(object sender, EventArgs e)
        {
            AircraftSortNumber = 3;
            updateSort();
        }
        private void rBtnMaxSpeed_CheckedChanged(object sender, EventArgs e)
        {
            AircraftSortNumber = 4;
            updateSort();
        }
        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            AircraftSortNumber = 0;
            updateSort();
        }

        private void updateSort()
        {
            if (searchWasCompleted == true)
                SearchAircraft();
            else
                LoadAircrafts();
        }

        private void btnPilotsFlewOnTheDate_Click(object sender, EventArgs e)
        {
            List<Pilot> pilots = _pilotRepository.GetPilotsByFlightDate(date.Value.Date);

            var formListPilots = new FormListPilots(this);
            formListPilots.Show();

            PilotsReadyForList?.Invoke(this, pilots);
        }
        private void btnAircraftByFlight_Click(object sender, EventArgs e)
        {
            if (!decimal.TryParse(textBoxHours.Text, out decimal Hours))
            {
                MessageBox.Show("Проверьте правильность времени полёта.");
                return;
            }

            List<Aircraft> aircrafts = _aircraftRepository.GetAircraftByFlightHours(Hours);   // из репозитория/БД

            var formListAircrafts = new FormListAircrafts(this);
            formListAircrafts.Show();

            AircraftsByFlightHoursReady?.Invoke(this, aircrafts);

        }
    }
}
