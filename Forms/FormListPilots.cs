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
    public partial class FormListPilots : Form
    {
        private readonly Form1 _source;

        public FormListPilots(Form1 source)
        {
            InitializeComponent();
            _source = source;

            _source.PilotsReadyForList += OnPilotsReady;
        }

        private void OnPilotsReady(object sender, List<Pilot> pilots)
        {
            dataGridViewPilotsByFlightDate.DataSource = null;
            dataGridViewPilotsByFlightDate.DataSource = pilots;


            if (dataGridViewPilotsByFlightDate.Columns["PilotID"] != null)
            {
                dataGridViewPilotsByFlightDate.Columns["PilotID"].Visible = false;
            }
            if (dataGridViewPilotsByFlightDate.Columns["Flights"] != null)
            {
                dataGridViewPilotsByFlightDate.Columns["Flights"].Visible = false;
            }
            if (dataGridViewPilotsByFlightDate.Columns["Aircrafts"] != null)
            {
                dataGridViewPilotsByFlightDate.Columns["Aircrafts"].Visible = false;
            }
            if (dataGridViewPilotsByFlightDate.Columns["RankName"] != null)
            {
                dataGridViewPilotsByFlightDate.Columns["RankName"].Visible = false;
            }
            if (dataGridViewPilotsByFlightDate.Columns["Education"] != null)
            {
                dataGridViewPilotsByFlightDate.Columns["Education"].Visible = false;
            }

            dataGridViewPilotsByFlightDate.Columns["FullName"].HeaderText = "ФИО";
            dataGridViewPilotsByFlightDate.Columns["Address"].HeaderText = "Адрес";
            dataGridViewPilotsByFlightDate.Columns["Phone"].HeaderText = "Телефон";

        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _source.PilotsReadyForList -= OnPilotsReady;
            base.OnFormClosed(e);
        }

        private void btnHideListPilots_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}
