using System;
using System.Threading;
using System.Windows.Forms;


namespace ShellyPowerManager
{
    public partial class FormShellyPowerManager : Form
    {

        private string ASCOM_Driver_Name = "ASCOM.ShellyRelayController.Switch";

        private ASCOM.DriverAccess.Switch driver;

        public FormShellyPowerManager(string autoState = null)
        {
            InitializeComponent();
            try
            {
                driver = new ASCOM.DriverAccess.Switch(ASCOM_Driver_Name);
                driver.Connected = true;
                if (driver.Connected)
                    InitializeForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error connecting to Shelly Relay Controller: " + ex.Message, "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            SetUIState();
            switch (autoState)
            {
                case "Active":
                    DefaultButton_Click(this, EventArgs.Empty);
                    CloseButton_Click(null, null);
                    break;
                case "Standby":
                    StandbyButton_Click(this, EventArgs.Empty);
                    CloseButton_Click(null, null);
                    break;
                case "Optional":
                    AltSetButton_Click(this, EventArgs.Empty);
                    CloseButton_Click(null, null);
                    break;
                default:
                    break;
            }
        }

        private void FormShellyPowerManager_Form(object sender, FormClosingEventArgs e)
        {
            if (IsConnected(1))
                driver.Connected = false;
            Properties.Settings.Default.Save();
        }

        private void SetUIState()
        {

        }

        private bool IsConnected(int deviceNumber)
        {
            return (this.driver != null) && (driver.Connected == true);
        }

        private void InitializeForm()
        {
            PowerButton0.Enabled = false;
            PowerButton1.Enabled = false;
            PowerButton2.Enabled = false;
            PowerButton3.Enabled = false;
            PowerButton4.Enabled = false;
            PowerButton5.Enabled = false;
            PowerButton6.Enabled = false;
            PowerButton7.Enabled = false;
            PowerButton8.Enabled = false;
            PowerButton9.Enabled = false;
            PowerButton10.Enabled = false;
            PowerButton11.Enabled = false;
            PowerButton12.Enabled = false;
            PowerButton13.Enabled = false;
            PowerButton14.Enabled = false;
            PowerButton15.Enabled = false;

            if (driver == null)
                return;

            LoadPresetsToCheckBoxes();

            LightThemUp();

        }

        private void LightThemUp()
        {
            //Back colors all switch labels depending upon state of switch hardware -- red means on, green means off
            int maxSwitchNumber = driver.MaxSwitch;
            if (maxSwitchNumber > 0)
            {
                PowerButton0.Enabled = true;
                PowerButton0.Text = driver.GetSwitchName(0);
                PowerButton0.BackColor = driver.GetSwitch(0) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 1)
            {
                PowerButton1.Enabled = true;
                PowerButton1.Text = driver.GetSwitchName(1);
                PowerButton1.BackColor = driver.GetSwitch(1) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 2)
            {
                PowerButton2.Enabled = true;
                PowerButton2.Text = driver.GetSwitchName(2);
                PowerButton2.BackColor = driver.GetSwitch(2) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 3)
            {
                PowerButton3.Enabled = true;
                PowerButton3.Text = driver.GetSwitchName(3);
                PowerButton3.BackColor = driver.GetSwitch(3) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 4)
            {
                PowerButton4.Enabled = true;
                PowerButton4.Text = driver.GetSwitchName(4);
                PowerButton4.BackColor = driver.GetSwitch(4) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }

            if (maxSwitchNumber > 5)
            {
                PowerButton5.Enabled = true;
                PowerButton5.Text = driver.GetSwitchName(5);
                PowerButton5.BackColor = driver.GetSwitch(5) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 6)
            {
                PowerButton6.Enabled = true;
                PowerButton6.Text = driver.GetSwitchName(6);
                PowerButton6.BackColor = driver.GetSwitch(6) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 7)
            {
                PowerButton7.Enabled = true;
                PowerButton7.Text = driver.GetSwitchName(7);
                PowerButton7.BackColor = driver.GetSwitch(7) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 8)
            {
                PowerButton8.Enabled = true;
                PowerButton8.Text = driver.GetSwitchName(8);
                PowerButton8.BackColor = driver.GetSwitch(8) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 9)
            {
                PowerButton9.Enabled = true;
                PowerButton9.Text = driver.GetSwitchName(9);
                PowerButton9.BackColor = driver.GetSwitch(9) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 10)
            {
                PowerButton10.Enabled = true;
                PowerButton10.Text = driver.GetSwitchName(10);
                PowerButton10.BackColor = driver.GetSwitch(10) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 11)
            {
                PowerButton11.Enabled = true;
                PowerButton11.Text = driver.GetSwitchName(11);
                PowerButton11.BackColor = driver.GetSwitch(11) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 12)
            {
                PowerButton12.Enabled = true;
                PowerButton12.Text = driver.GetSwitchName(12);
                PowerButton12.BackColor = driver.GetSwitch(12) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 13)
            {
                PowerButton13.Enabled = true;
                PowerButton13.Text = driver.GetSwitchName(13);
                PowerButton13.BackColor = driver.GetSwitch(13) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 14)
            {
                PowerButton14.Enabled = true;
                PowerButton14.Text = driver.GetSwitchName(14);
                PowerButton14.BackColor = driver.GetSwitch(14) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
            if (maxSwitchNumber > 15)
            {
                PowerButton15.Enabled = true;
                PowerButton15.Text = driver.GetSwitchName(15);
                PowerButton15.BackColor = driver.GetSwitch(15) ? System.Drawing.Color.Red : System.Drawing.Color.Green;
            }
        }

        private void CloseButton_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ConfigureButton_Click(object sender, EventArgs e)
        {
            string id = ASCOM.DriverAccess.Switch.Choose(ASCOM_Driver_Name);

            // Exit if no device was selected
            if (string.IsNullOrEmpty(id))
                return;
            // Create this device
            ASCOM.DriverAccess.Switch device = new ASCOM.DriverAccess.Switch(id);
            // Connect to the device
            device.Connected = true;
            LightThemUp();
        }

        private void CheckButton_Click(object sender, EventArgs e)
        {
            LightThemUp();
        }

        private void LoadPresetsToCheckBoxes()
        {
            DefaultCheckBox0.Checked = Properties.Settings.Default.DB0;
            DefaultCheckBox1.Checked = Properties.Settings.Default.DB1;
            DefaultCheckBox2.Checked = Properties.Settings.Default.DB2;
            DefaultCheckBox3.Checked = Properties.Settings.Default.DB3;
            DefaultCheckBox4.Checked = Properties.Settings.Default.DB4;
            DefaultCheckBox5.Checked = Properties.Settings.Default.DB5;
            DefaultCheckBox6.Checked = Properties.Settings.Default.DB6;
            DefaultCheckBox7.Checked = Properties.Settings.Default.DB7;
            DefaultCheckBox8.Checked = Properties.Settings.Default.DB8;
            DefaultCheckBox9.Checked = Properties.Settings.Default.DB9;
            DefaultCheckBox10.Checked = Properties.Settings.Default.DB10;
            DefaultCheckBox11.Checked = Properties.Settings.Default.DB11;
            DefaultCheckBox12.Checked = Properties.Settings.Default.DB12;
            DefaultCheckBox13.Checked = Properties.Settings.Default.DB13;
            DefaultCheckBox14.Checked = Properties.Settings.Default.DB14;
            DefaultCheckBox15.Checked = Properties.Settings.Default.DB15;

            StandbyCheckbox0.Checked = Properties.Settings.Default.PB0;
            StandbyCheckbox1.Checked = Properties.Settings.Default.PB1;
            StandbyCheckbox2.Checked = Properties.Settings.Default.PB2;
            StandbyCheckbox3.Checked = Properties.Settings.Default.PB3;
            StandbyCheckbox4.Checked = Properties.Settings.Default.PB4;
            StandbyCheckbox5.Checked = Properties.Settings.Default.PB5;
            StandbyCheckbox6.Checked = Properties.Settings.Default.PB6;
            StandbyCheckbox7.Checked = Properties.Settings.Default.PB7;
            StandbyCheckbox8.Checked = Properties.Settings.Default.PB8;
            StandbyCheckbox9.Checked = Properties.Settings.Default.PB9;
            StandbyCheckbox10.Checked = Properties.Settings.Default.PB10;
            StandbyCheckbox11.Checked = Properties.Settings.Default.PB11;
            StandbyCheckbox12.Checked = Properties.Settings.Default.PB12;
            StandbyCheckbox13.Checked = Properties.Settings.Default.PB13;
            StandbyCheckbox14.Checked = Properties.Settings.Default.PB14;
            StandbyCheckbox15.Checked = Properties.Settings.Default.PB15;

            AltCheckbox0.Checked = Properties.Settings.Default.AB0;
            AltCheckbox1.Checked = Properties.Settings.Default.AB1;
            AltCheckbox2.Checked = Properties.Settings.Default.AB2;
            AltCheckbox3.Checked = Properties.Settings.Default.AB3;
            AltCheckbox4.Checked = Properties.Settings.Default.AB4;
            AltCheckbox5.Checked = Properties.Settings.Default.AB5;
            AltCheckbox6.Checked = Properties.Settings.Default.AB6;
            AltCheckbox7.Checked = Properties.Settings.Default.AB7;
            AltCheckbox8.Checked = Properties.Settings.Default.AB8;
            AltCheckbox9.Checked = Properties.Settings.Default.AB9;
            AltCheckbox10.Checked = Properties.Settings.Default.AB10;
            AltCheckbox11.Checked = Properties.Settings.Default.AB11;
            AltCheckbox12.Checked = Properties.Settings.Default.AB12;
            AltCheckbox13.Checked = Properties.Settings.Default.AB13;
            AltCheckbox14.Checked = Properties.Settings.Default.AB14;
            AltCheckbox15.Checked = Properties.Settings.Default.AB15;
        }

        private void DefaultButton_Click(object sender, EventArgs e)
        {
            int maxSwitch = driver.MaxSwitch;
            if (maxSwitch > 0)
                driver.SetSwitch(0, DefaultCheckBox0.Checked);
            if (maxSwitch > 1)
                driver.SetSwitch(1, DefaultCheckBox1.Checked);
            if (maxSwitch > 2)
                driver.SetSwitch(2, DefaultCheckBox2.Checked);
            if (maxSwitch > 3)
                driver.SetSwitch(3, DefaultCheckBox3.Checked);
            if (maxSwitch > 4)
                driver.SetSwitch(4, DefaultCheckBox4.Checked);
            if (maxSwitch > 5)
                driver.SetSwitch(5, DefaultCheckBox5.Checked);
            if (maxSwitch > 6)
                driver.SetSwitch(6, DefaultCheckBox6.Checked);
            if (maxSwitch > 7)
                driver.SetSwitch(7, DefaultCheckBox7.Checked);
            if (maxSwitch > 8)
                driver.SetSwitch(8, DefaultCheckBox8.Checked);
            if (maxSwitch > 9)
                driver.SetSwitch(9, DefaultCheckBox9.Checked);
            if (maxSwitch > 10)
                driver.SetSwitch(10, DefaultCheckBox10.Checked);
            if (maxSwitch > 11)
                driver.SetSwitch(11, DefaultCheckBox11.Checked);
            if (maxSwitch > 12)
                driver.SetSwitch(12, DefaultCheckBox12.Checked);
            if (maxSwitch > 13)
                driver.SetSwitch(13, DefaultCheckBox13.Checked);
            if (maxSwitch > 14)
                driver.SetSwitch(14, DefaultCheckBox14.Checked);
            if (maxSwitch > 15)
                driver.SetSwitch(15, DefaultCheckBox15.Checked);
            LightThemUp();
        }

        private void StandbyButton_Click(object sender, EventArgs e)
        {
            int maxSwitch = driver.MaxSwitch;
            if (maxSwitch > 0)
                driver.SetSwitch(0, StandbyCheckbox0.Checked);
            if (maxSwitch > 1)
                driver.SetSwitch(1, StandbyCheckbox1.Checked);
            if (maxSwitch > 2)
                driver.SetSwitch(2, StandbyCheckbox2.Checked);
            if (maxSwitch > 3)
                driver.SetSwitch(3, StandbyCheckbox3.Checked);
            if (maxSwitch > 4)
                driver.SetSwitch(4, StandbyCheckbox4.Checked);
            if (maxSwitch > 5)
                driver.SetSwitch(5, StandbyCheckbox5.Checked);
            if (maxSwitch > 6)
                driver.SetSwitch(6, StandbyCheckbox6.Checked);
            if (maxSwitch > 7)
                driver.SetSwitch(7, StandbyCheckbox7.Checked);
            if (maxSwitch > 8)
                driver.SetSwitch(8, StandbyCheckbox8.Checked);
            if (maxSwitch > 9)
                driver.SetSwitch(9, StandbyCheckbox9.Checked);
            if (maxSwitch > 10)
                driver.SetSwitch(10, StandbyCheckbox10.Checked);
            if (maxSwitch > 11)
                driver.SetSwitch(11, StandbyCheckbox11.Checked);
            if (maxSwitch > 12)
                driver.SetSwitch(12, StandbyCheckbox12.Checked);
            if (maxSwitch > 13)
                driver.SetSwitch(13, StandbyCheckbox13.Checked);
            if (maxSwitch > 14)
                driver.SetSwitch(14, StandbyCheckbox14.Checked);
            if (maxSwitch > 15)
                driver.SetSwitch(15, StandbyCheckbox15.Checked);
            LightThemUp();
        }

        private void AltSetButton_Click(object sender, EventArgs e)
        {
            int maxSwitch = driver.MaxSwitch;
            if (maxSwitch > 0)
                driver.SetSwitch(0, AltCheckbox0.Checked);
            if (maxSwitch > 1)
                driver.SetSwitch(1, AltCheckbox1.Checked);
            if (maxSwitch > 2)
                driver.SetSwitch(2, AltCheckbox2.Checked);
            if (maxSwitch > 3)
                driver.SetSwitch(3, AltCheckbox3.Checked);
            if (maxSwitch > 4)
                driver.SetSwitch(4, AltCheckbox4.Checked);
            if (maxSwitch > 5)
                driver.SetSwitch(5, AltCheckbox5.Checked);
            if (maxSwitch > 6)
                driver.SetSwitch(6, AltCheckbox6.Checked);
            if (maxSwitch > 7)
                driver.SetSwitch(7, AltCheckbox7.Checked);
            if (maxSwitch > 8)
                driver.SetSwitch(8, AltCheckbox8.Checked);
            if (maxSwitch > 9)
                driver.SetSwitch(9, AltCheckbox9.Checked);
            if (maxSwitch > 10)
                driver.SetSwitch(10, AltCheckbox10.Checked);
            if (maxSwitch > 11)
                driver.SetSwitch(11, AltCheckbox11.Checked);
            if (maxSwitch > 12)
                driver.SetSwitch(12, AltCheckbox12.Checked);
            if (maxSwitch > 13)
                driver.SetSwitch(13, AltCheckbox13.Checked);
            if (maxSwitch > 14)
                driver.SetSwitch(14, AltCheckbox14.Checked);
            if (maxSwitch > 15)
                driver.SetSwitch(15, AltCheckbox15.Checked);
            LightThemUp();
        }

        #region power button handlers
        //Controls on/off status of each power control toggle

        private void PowerButton0_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(0, !driver.GetSwitch(0));
            LightThemUp();
        }

        private void PowerButton1_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(1, !driver.GetSwitch(1));
            LightThemUp();
        }

        private void PowerButton2_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(2, !driver.GetSwitch(2));
            LightThemUp();
        }

        private void PowerButton3_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(3, !driver.GetSwitch(3));
            LightThemUp();
        }

        private void PowerButton4_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(4, !driver.GetSwitch(4));
            LightThemUp();
        }

        private void PowerButton5_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(5, !driver.GetSwitch(5));
            LightThemUp();
        }

        private void PowerButton6_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(6, !driver.GetSwitch(6));
            LightThemUp();
        }

        private void PowerButton7_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(7, !driver.GetSwitch(7));
            LightThemUp();
        }

        private void PowerButton8_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(8, !driver.GetSwitch(8));
            LightThemUp();
        }

        private void PowerButton9_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(9, !driver.GetSwitch(9));
            LightThemUp();
        }

        private void PowerButton10_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(10, !driver.GetSwitch(10));
            LightThemUp();
        }

        private void PowerButton11_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(11, !driver.GetSwitch(11));
            LightThemUp();
        }

        private void PowerButton12_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(12, !driver.GetSwitch(12));
            LightThemUp();
        }

        private void PowerButton13_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(13, !driver.GetSwitch(13));
            LightThemUp();
        }

        private void PowerButton14_Click(object sender, EventArgs e)
        {
            //Toggle switch
            driver.SetSwitch(14, !driver.GetSwitch(14));
            LightThemUp();
        }

        private void PowerButton15_Click(object sender, EventArgs e)
        {

        }

        #endregion

        #region checkbox save handlers

        //precongured power state sets (on/off)

        //Standby Checkbox entry

        private void StandbyCheckbox0_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB0 = StandbyCheckbox0.Checked;
        }

        private void StandbyCheckbox1_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB1 = StandbyCheckbox1.Checked;
        }

        private void StandbyCheckbox2_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB2 = StandbyCheckbox2.Checked;
        }

        private void StandbyCheckbox3_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB3 = StandbyCheckbox3.Checked;
        }

        private void StandbyCheckbox4_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB4 = StandbyCheckbox4.Checked;
        }

        private void StandbyCheckbox5_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB5 = StandbyCheckbox5.Checked;
        }

        private void StandbyCheckbox6_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB6 = StandbyCheckbox6.Checked;
        }

        private void StandbyCheckbox7_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB7 = StandbyCheckbox7.Checked;
        }

        private void StandbyCheckbox8_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB8 = StandbyCheckbox8.Checked;
        }

        private void StandbyCheckbox9_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB9 = StandbyCheckbox9.Checked;
        }

        private void StandbyCheckbox10_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB10 = StandbyCheckbox10.Checked;
        }

        private void StandbyCheckbox11_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB11 = StandbyCheckbox11.Checked;
        }

        private void StandbyCheckbox12_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB12 = StandbyCheckbox12.Checked;
        }

        private void StandbyCheckbox13_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB13 = StandbyCheckbox13.Checked;
        }

        private void StandbyCheckbox14_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB14 = StandbyCheckbox14.Checked;
        }

        private void StandbyCheckbox15_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PB15 = StandbyCheckbox15.Checked;
        }

        //Alternate Checkbox Entry

        private void AltCheckbox0_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB0 = AltCheckbox0.Checked;
        }

        private void AltCheckbox1_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB1 = AltCheckbox1.Checked;
        }

        private void AltCheckbox2_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB2 = AltCheckbox2.Checked;
        }

        private void AltCheckbox3_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB3 = AltCheckbox3.Checked;
        }

        private void AltCheckbox4_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB4 = AltCheckbox4.Checked;
        }

        private void AltCheckbox5_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB5 = AltCheckbox5.Checked;
        }

        private void AltCheckbox6_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB6 = AltCheckbox6.Checked;
        }

        private void AltCheckbox7_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB7 = AltCheckbox7.Checked;
        }

        private void AltCheckbox8_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB8 = AltCheckbox8.Checked;
        }

        private void AltCheckbox9_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB9 = AltCheckbox9.Checked;
        }

        private void AltCheckbox10_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB10 = AltCheckbox10.Checked;
        }

        private void AltCheckbox11_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB11 = AltCheckbox11.Checked;
        }

        private void AltCheckbox12_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB12 = AltCheckbox12.Checked;
        }

        private void AltCheckbox13_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB13 = AltCheckbox13.Checked;
        }

        private void AltCheckbox14_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB14 = AltCheckbox14.Checked;
        }

        private void AltCheckbox15_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AB15 = AltCheckbox15.Checked;
        }

        //Default check box entry

        private void DefaultCheckBox0_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB0 = DefaultCheckBox0.Checked;
        }

        private void DefaultCheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB1 = DefaultCheckBox1.Checked;
        }

        private void DefaultCheckBox2_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB2 = DefaultCheckBox2.Checked;
        }

        private void DefaultCheckBox3_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB3 = DefaultCheckBox3.Checked;
        }

        private void DefaultCheckBox4_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB4 = DefaultCheckBox4.Checked;
        }

        private void DefaultCheckBox5_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB5 = DefaultCheckBox5.Checked;
        }

        private void DefaultCheckBox6_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB6 = DefaultCheckBox6.Checked;
        }

        private void DefaultCheckBox7_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB7 = DefaultCheckBox7.Checked;
        }

        private void DefaultCheckBox8_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB8 = DefaultCheckBox8.Checked;
        }

        private void DefaultCheckBox9_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB9 = DefaultCheckBox9.Checked;
        }

        private void DefaultCheckBox10_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB10 = DefaultCheckBox10.Checked;
        }

        private void DefaultCheckBox11_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB11 = DefaultCheckBox11.Checked;
        }

        private void DefaultCheckBox12_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB12 = DefaultCheckBox12.Checked;
        }

        private void DefaultCheckBox13_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB13 = DefaultCheckBox13.Checked;
        }

        private void DefaultCheckBox14_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB14 = DefaultCheckBox14.Checked;
        }

        private void DefaultCheckBox15_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.DB15 = DefaultCheckBox15.Checked;
        }

        #endregion

    }
}

