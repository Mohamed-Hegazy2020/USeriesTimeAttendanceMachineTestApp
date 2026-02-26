using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using USeriesMachineManagement;

namespace USeriesMachineTest
{
    public partial class MainForm : Form
    {
        private IDeviceManagement _deviceManager;
        private int machinNum = 1;
        private bool deviceOpened = false;
        List<LogInfo> logData = new List<LogInfo>();
        //List<UserInfo> UsersData = new List<UserInfo>();

        public MainForm()
        {
            try
            {
                InitializeComponent();
                _deviceManager = new DeviceManager();
                //device default values
                connectTypeCombox.SelectedIndex = 1;
                cmbComPort.SelectedIndex = 0;

                textIpAddress.Text = "192.168.1.28";
                textPort.Text = "5005";
                textPassword.Text = "0";

                P2SPort.Text = "0";
                P2STimeOut.Text = "0";

                cmbMachineNumber.SelectedIndex = 0;
            }
            catch (Exception)
            {

                
            }

        }

        private void DisableFormControlsExcept(Control excluded)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl != excluded)
                    ctrl.Enabled = false;
            }
        }
        private void EnableFormControls()
        {
            foreach (Control ctrl in this.Controls)
                ctrl.Enabled = true;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void connectTypeCombox_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox comboBox = (ComboBox)sender;
            string selectedConenction = (string)comboBox.SelectedItem;
            int resultIndex = -1;
            resultIndex = comboBox.FindStringExact(selectedConenction);

            switch (resultIndex)
            {
                case 0: 
                    {
                        //for connection by common port
                        cmbComPort.Enabled = true;

                        textIpAddress.Enabled = false;
                        textPort.Enabled = false;
                        textPassword.Enabled = false;

                        P2SPort.Enabled = false;
                        P2STimeOut.Enabled = false;
                    }
                    break;
                case 1: 
                    {
                        //Network(TCP / IP) connection
                        cmbComPort.Enabled = false;

                        textIpAddress.Enabled = true;
                        textPort.Enabled = true;
                        textPassword.Enabled = true;

                        P2SPort.Enabled = false;
                        P2STimeOut.Enabled = false;

                    }
                    break;
                case 2: 
                    {
                        cmbComPort.Enabled = false;

                        textIpAddress.Enabled = false;
                        textPort.Enabled = false;
                        textPassword.Enabled = false;

                        P2SPort.Enabled = true;
                        P2STimeOut.Enabled = true;
                    }
                    break;
                case 3:  
                    {
                        //For USB connection
                        cmbComPort.Enabled = false;

                        textIpAddress.Enabled = false;
                        textPort.Enabled = false;
                        textPassword.Enabled = false;

                        P2SPort.Enabled = false;
                        P2STimeOut.Enabled = false;
                    }
                    break;
            }
        }


        private void InstallSdkButton_Click(object sender, EventArgs e)
        {
            try
            {
                //string sdkFolder = @"E:\Tidal_2025\USeriesMachineTest\DLLsToRegister";
                string sdkFolder = $@"{AppDomain.CurrentDomain.BaseDirectory}DLLsToRegister";
                if (Directory.Exists(sdkFolder))
                {
                    Helper.RegisterBiometricSdk(sdkFolder);
                    MessageBox.Show("Sdk registered successfully, for extra info see the log file.");
                }
                else
                {
                    MessageBox.Show($"Cant not find {sdkFolder}");
                }

            }
            catch (Exception ex)
            {
                Log.Error(ex.Message, "Sdk Registeration Erorr");
            }
        }

        private bool SetDeviceConfig(IDeviceManagement device)
        {
            bool success = true;
            int connectType = connectTypeCombox.SelectedIndex ;
            int comPort = cmbComPort.SelectedIndex + 1;
            int devicePort = Convert.ToInt32(textPort.Text);
            int devicePassword = Convert.ToInt32(textPassword.Text);
            string deviceIP = textIpAddress.Text;
            int p2sPort = Convert.ToInt32(P2SPort.Text);
            int p2sTimeout = Convert.ToInt32(P2STimeOut.Text);

            switch (connectType)
            {
                //connection by communication Port
                case (int)Helper.CURDEVICETYPE.DEVICE_COM:
                    _deviceManager.SetCommPort(comPort);//communication Port
                    _deviceManager.SetBaudrate(38400);//communication speed
                    break;

                //TCP/IP (Ethernet / LAN)
                case (int)Helper.CURDEVICETYPE.DEVICE_NET:
                    success = _deviceManager.SetIPAddress(deviceIP, devicePort, devicePassword);
                    if (!success)
                    {
                        Log.Error($"Failed to set IP address {deviceIP}");
                        MessageBox.Show("Failed to set IP address.");                          
                    }
                    break;
                //For USB connection
                case (int)Helper.CURDEVICETYPE.DEVICE_USB:
                    _deviceManager.SetIsUSB(true);
                    break;

                case (int)Helper.CURDEVICETYPE.DEVICE_P2S:
                    _deviceManager.SetServerPortandtick(p2sPort, p2sTimeout);
                    break;
            }

            return success;
        }
        private async void btnOpenDev_Click(object sender, EventArgs e)
        {
            
            try
            {
                DisableFormControlsExcept((Button)sender);
                bool result;
                //bool deviceConnected = false;
                int machineNum = cmbMachineNumber.SelectedIndex +1;           

                result = SetDeviceConfig(_deviceManager);
                if (result)
                {
                    result = await _deviceManager.OpenAsync(machinNum);
                    if (result)
                    {
                        MessageBox.Show("Connected successfully");
                    }
                    else
                    {
                        MessageBox.Show("Faild to connect to the device");
                    }
                }
        
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            EnableFormControls();

        }

  

        private async void btnGetLogs_Click(object sender, EventArgs e)
        {           
            DisableFormControlsExcept((Button)sender);

            logData = new List<LogInfo>();
            btnGetLogs.Enabled = false;
            btnOpenDev.Enabled = false;
            Cursor = Cursors.WaitCursor;

            //for (int i = 1; i <= 20; i++)
            //{
            //    logData.Add(new LogInfo
            //    {
            //        dwTMachineNumber = 1,
            //        dwEnrollNumber = 1000 + i,
            //        dwEMachineNumber = 1,
            //        dwVerifyMode = 1,
            //        dwInout = i % 2,
            //        dwEvent = 0,
            //        dwYear = 2026,
            //        dwMonth = 2,
            //        dwDay = 9,
            //        dwHour = 8 + (i % 10),
            //        dwMinute = (i * 3) % 60,
            //        dwSecond = (i * 7) % 60
            //    });
            //}

            //var form = new AttendanceForm(logData);
            //form.ShowDialog();


            try
            {              

                bool result = false;
                int machineNum = cmbMachineNumber.SelectedIndex +1;
                string deviceIP = textIpAddress.Text;

                result = SetDeviceConfig(_deviceManager);

                // Open device
                if (result)
                {
                    result = await _deviceManager.OpenAsync(machineNum);
                    if (!result)
                    {
                        Log.Error($"Failed to open device {deviceIP}");
                        MessageBox.Show("Failed to open device.");
                        return;
                    }

                    deviceOpened = true;
                    Log.Information($"Device {deviceIP} connected successfully");

                    //Get the device logs
                    logData = await _deviceManager.GetAllGLogDataAsync(machineNum);
                    Log.Information($"Downloaded {logData.Count} logs from device {deviceIP}");

                    //Show logs in AttendanceForm
                    var form = new AttendanceForm(logData);
                    form.ShowDialog();
                }
            
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Device Error");
                MessageBox.Show(ex.Message, "Device Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (deviceOpened)
                {
                    await _deviceManager.CloseAsync();
                    deviceOpened = false;
                }
                EnableFormControls();
                btnGetLogs.Enabled = true;
                btnOpenDev.Enabled = true;
                Cursor = Cursors.Arrow;
            }
        }

     
        private async void btnGetUsers_Click(object sender, EventArgs e)
        {
            DisableFormControlsExcept((Button)sender);
            btnGetUsers.Enabled = false;
            btnOpenDev.Enabled = false;
            Cursor = Cursors.WaitCursor;

            //for (int i = 1; i <= 20; i++)
            //{
            //    UsersData.Add(new UserInfo
            //    {
            //        EnrollNumber = 1000 + i,
            //        Name = "abc" + i,
            //        Enable = 0,
            //        Privilege = 1,
            //    });
            //}

            //var form = new UsersForm(UsersData);
            //form.ShowDialog();

            try
            {

            bool result = false;
            int machineNum = cmbMachineNumber.SelectedIndex +1;
            string deviceIP = textIpAddress.Text;
            result = SetDeviceConfig(_deviceManager);
                // Open device
                if (result)
                {
                    result = await _deviceManager.OpenAsync(machineNum);
                    if (!result)
                    {
                        Log.Error($"Failed to open device {deviceIP}");
                        MessageBox.Show("Failed to open device.");
                        return;
                    }

                    deviceOpened = true;
                    Log.Information($"Device {deviceIP} connected successfully");

                    var users = await _deviceManager.GetAllUsersAsync(machineNum);
                    Log.Information($"Downloaded {users.Count} users from device {deviceIP}");

                    // Show users
                    var form1 = new UsersForm(users);
                    form1.ShowDialog();
                }
    
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Device Error");
                MessageBox.Show(ex.Message, "Device Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (deviceOpened)
                {
                    await _deviceManager.CloseAsync();
                    deviceOpened = false;
                }
                EnableFormControls();
                btnGetUsers.Enabled = true;
                btnOpenDev.Enabled = true;
                Cursor = Cursors.Arrow;
            }
        }

        private async void btnGetDeviceInfo_ClickAsync(object sender, EventArgs e)
        {
            try
            {
                DisableFormControlsExcept((Button)sender);
                int machineNum = cmbMachineNumber.SelectedIndex +1;
                var dInfo = await _deviceManager.GetDeviceInfoAsync(machineNum);
                if (dInfo != null)
                {
                    MessageBox.Show(dInfo.ToString(), "Device Info");
                }
                else
                {
                    MessageBox.Show("Failed to read device info", "Device Info");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Device Info");
            }
            finally 
            {
                EnableFormControls();
            }   
        }

        private void btnShowLogFile_Click(object sender, EventArgs e)
        {
            try
            {
                string logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
                string logFile = Path.Combine(logDir, $"Day-{DateTime.Now:yyyy-MM-dd}.log");

                if (File.Exists(logFile))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = logFile,
                        UseShellExecute = true
                    });
                }
                else if (Directory.Exists(logDir))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = logDir,
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show("Log folder not found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Unable to open log file");
            }
        }

    }
}
