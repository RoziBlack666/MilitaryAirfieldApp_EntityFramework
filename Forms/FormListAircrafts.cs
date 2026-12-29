using MilitaryAirfieldApp.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MilitaryAirfieldApp.Forms
{
    public partial class FormListAircrafts : Form
    {
        private readonly Form1 _source;

        public FormListAircrafts(Form1 source)
        {
            InitializeComponent();
            _source = source;

            _source.AircraftsByFlightHoursReady += OnAircraftsReady;
        }

        private void OnAircraftsReady(object sender, List<Aircraft> aircrafts)
        {
            dataGridViewAircraftsByFlightHours.DataSource = null;
            dataGridViewAircraftsByFlightHours.DataSource = aircrafts;

            if (dataGridViewAircraftsByFlightHours.Columns["AircraftID"] != null)
            {
                dataGridViewAircraftsByFlightHours.Columns["AircraftID"].Visible = false;
            }
            if (dataGridViewAircraftsByFlightHours.Columns["Flights"] != null)
            {
                dataGridViewAircraftsByFlightHours.Columns["Flights"].Visible = false;
            }
            if (dataGridViewAircraftsByFlightHours.Columns["Pilots"] != null)
            {
                dataGridViewAircraftsByFlightHours.Columns["Pilots"].Visible = false;
            }
            if (dataGridViewAircraftsByFlightHours.Columns["TakeOffWeight"] != null)
            {
                dataGridViewAircraftsByFlightHours.Columns["TakeOffWeight"].Visible = false;
            }
            if (dataGridViewAircraftsByFlightHours.Columns["MaxSpeed"] != null)
            {
                dataGridViewAircraftsByFlightHours.Columns["MaxSpeed"].Visible = false;
            }

            dataGridViewAircraftsByFlightHours.Columns["AircraftNumber"].HeaderText = "Номер самолёта";
            dataGridViewAircraftsByFlightHours.Columns["AircraftModel"].HeaderText = "Модель самолёта";            
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _source.AircraftsByFlightHoursReady -= OnAircraftsReady;
            base.OnFormClosed(e);
        }

        public FormListAircrafts()
        {
            InitializeComponent();
        }

        private void btnHideListPilots_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
