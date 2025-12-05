using System;
using System.Drawing;
using System.Windows.Forms;

namespace GUI_Hemodinamik
{
    // 1. DEFINISI STATE
    public enum State
    {
        NORMAL = 0,
        BRADIKARDIA = 1,
        TAKIKARDIA = 2,
        HIPOTENSI = 3,
        HIPERTENSI = 4,
        KRISIS_HIPERTENSI = 5,
        HIPOKSIA = 6,
        DISTRES_PERNAPASAN = 7,
        HIPERLAKTATEMIA = 8,
        HIPERTERMIA = 9,
        HIPOTERMIA = 10,
        SHOCK_HIPOVOLEMIK = 11,
        SHOCK_SEPTIK = 12,
        CARDIAC_ARREST_RISK = 13
    }

    public partial class Form1 : Form
    {
        public State CurrentState = State.NORMAL;

        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // --- A. BACA SENSOR ---
            bool hr_low = checkBox1.Checked;
            bool hr_high = checkBox2.Checked;
            bool sbp_low = checkBox3.Checked;
            bool sbp_high = checkBox4.Checked;
            bool spo2_low = checkBox5.Checked;
            bool rr_abnormal = checkBox6.Checked;
            bool laktat_high = checkBox7.Checked;
            bool suhu_high = checkBox8.Checked;
            bool suhu_low = checkBox9.Checked;

            // --- B. LOGIKA DIAGNOSA ---
            CurrentState = State.NORMAL;

            // Level 1: Kombinasi Kritis
            if (hr_low && spo2_low) CurrentState = State.CARDIAC_ARREST_RISK;
            else if (laktat_high && (suhu_high || suhu_low)) CurrentState = State.SHOCK_SEPTIK;
            else if (hr_high && sbp_low) CurrentState = State.SHOCK_HIPOVOLEMIK;
            else if (spo2_low && rr_abnormal) CurrentState = State.DISTRES_PERNAPASAN;
            else if (sbp_high && hr_high) CurrentState = State.KRISIS_HIPERTENSI;

            // Level 2: Gejala Tunggal
            else if (CurrentState == State.NORMAL)
            {
                if (hr_low) CurrentState = State.BRADIKARDIA;
                else if (hr_high) CurrentState = State.TAKIKARDIA;
                else if (sbp_low) CurrentState = State.HIPOTENSI;
                else if (sbp_high) CurrentState = State.HIPERTENSI;
                else if (spo2_low) CurrentState = State.HIPOKSIA;
                else if (rr_abnormal) CurrentState = State.DISTRES_PERNAPASAN;
                else if (laktat_high) CurrentState = State.HIPERLAKTATEMIA;
                else if (suhu_high) CurrentState = State.HIPERTERMIA;
                else if (suhu_low) CurrentState = State.HIPOTERMIA;
            }

            // --- C. TENTUKAN RESPON AKTUATOR ---
            // Ini menerjemahkan Status Pasien -> Tindakan Alat 
            string responAlat = "";

            switch (CurrentState)
            {
                case State.NORMAL:
                    responAlat = "✅ STANDBY: Lanjutkan Monitoring Rutin.";
                    break;

                case State.HIPOKSIA:
                case State.DISTRES_PERNAPASAN:
                    responAlat = "⚠️ AKTUATOR: Nyalakan Oksigen Flow & Nebulizer.";
                    break;

                case State.HIPOTENSI:
                case State.SHOCK_HIPOVOLEMIK:
                case State.SHOCK_SEPTIK:
                    responAlat = "💧 AKTUATOR: Start Infusion Pump (Cairan IV/Vasopresor).";
                    break;

                case State.HIPERTERMIA:
                    responAlat = "❄️ AKTUATOR: Aktifkan Cooling Pad (Pendingin).";
                    break;

                case State.HIPOTERMIA:
                    responAlat = "🔥 AKTUATOR: Aktifkan Heating Pad (Penghangat).";
                    break;

                case State.KRISIS_HIPERTENSI:
                case State.HIPERTENSI:
                    responAlat = "💊 AKTUATOR: Syringe Pump (Obat Anti-Hipertensi).";
                    break;

                case State.CARDIAC_ARREST_RISK:
                    responAlat = "🚨 DARURAT: Alarm Code Blue! Siapkan Defibrilator.";
                    break;

                default:
                    responAlat = "⚠️ PERINGATAN: Hubungi Dokter & Cek Vital.";
                    break;
            }

            // --- D. TAMPILKAN HASIL ---
            // Kita gabungkan Status + Respon Alat di satu label
            lblHasil.Text = $"STATUS: {CurrentState}\n\n{responAlat}";

            // --- E. PEWARNAAN ---
            if (CurrentState == State.NORMAL)
            {
                lblHasil.BackColor = Color.DarkGreen;
                lblHasil.ForeColor = Color.White;
                this.BackColor = Color.LightGreen;
            }
            else if ((int)CurrentState > 10) // Kritis
            {
                lblHasil.BackColor = Color.DarkRed;
                lblHasil.ForeColor = Color.Yellow;
                this.BackColor = Color.MistyRose;
            }
            else // Sakit Biasa
            {
                lblHasil.BackColor = Color.OrangeRed;
                lblHasil.ForeColor = Color.White;
                this.BackColor = Color.LemonChiffon;
            }
        }
    }
}