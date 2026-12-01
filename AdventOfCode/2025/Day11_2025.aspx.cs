using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using WebGrease.Extensions;

namespace AdventOfCode
{
    public partial class Day11_2025 : System.Web.UI.Page
    {
        Dictionary<String, Device> devices = new Dictionary<String, Device>();
        int totalPaths = 0;
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            foreach (String line in contents)
            {
                String[] deviceOutputs = line.Split(' ');

                String deviceName = deviceOutputs[0].Substring(0, deviceOutputs[0].Length-1);

                List<String> connectedDeviceList= new List<string>();

                for (int i = 1; i < deviceOutputs.Length; i++)
                {
                    connectedDeviceList.Add(deviceOutputs[i]);
                }

                Device device = new Device(deviceName, connectedDeviceList);
                devices.Add(deviceName, device);
            }

            Device outputDevice = new Device("out", new List<String>());
            devices.Add("out", outputDevice);

            foreach (Device device in devices.Values)
            {
                foreach (String connectedDeviceName in device.connectedDeviceList)
                {
                    Device connectedDevice = devices[connectedDeviceName];

                    device.addConnectedDevice(ref connectedDevice);
                }
            }

            List<Device> yourDevices;
            
            if (cbCheckYou.Checked)
            {
                yourDevices = devices["you"].connectedDevices;
            }
            else
            {
                yourDevices = devices["svr"].connectedDevices;
            }

            Debug.WriteLine("Started Looking");

            calculatePaths(yourDevices, new List<string>());

            lblResult.Text = "The total number of paths is " + totalPaths;
            Debug.WriteLine(lblResult.Text);
        }

        public void calculatePaths(List<Device> deviceList, List<String> alreadyCheckedDevices = null)
        {
            foreach (Device device in deviceList)
            {
                List<String> checkedDevices = new List<String>();
                checkedDevices = alreadyCheckedDevices.ToList();

                if (device.name == "out")
                {
                    if ((checkedDevices.Contains("dac") && checkedDevices.Contains("fft")) || (cbCheckYou.Checked == true))
                    {
                        totalPaths += 1;
                    }

                    break;
                }
                else
                {
                    if (!checkedDevices.Contains(device.name))
                    {
                        checkedDevices.Add(device.name);

                        calculatePaths(device.connectedDevices, checkedDevices);
                    }
                }
            }
        }

        public class Device
        {
            public string name;
            public List<Device> connectedDevices { get; set; }
            public List<String> connectedDeviceList { get; set; }
            public List<String> checkedDevices { get; set; }

            public Device(String name, List<String> connectedDeviceList)
            {
                this.name = name;
                this.connectedDeviceList = connectedDeviceList;
                connectedDevices = new List<Device>();
                checkedDevices = new List<String>();
            }

            public void addConnectedDevice(ref Device device)
            {
                connectedDevices.Add(device);
            }

            public void addCheckedDevice(String device)
            {
                checkedDevices.Add(device);
            }
        }
    }
}