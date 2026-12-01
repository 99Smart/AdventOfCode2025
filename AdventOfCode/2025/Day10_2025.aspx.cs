using Microsoft.Ajax.Utilities;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using WebGrease.Extensions;

namespace AdventOfCode
{
    public partial class Day10_2025 : System.Web.UI.Page
    {
        public int totalPresses = 0;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);
            List<MachineKey> machines = new List<MachineKey>();

            foreach (String content in contents)
            {
                String[] machineData = content.Split(' ');

                String output = machineData[0];
                String voltage = machineData[machineData.Length - 1];
                voltage = voltage.Substring(1, voltage.Length - 2);

                List<String> buttons = new List<string>();

                for (int i = 1; i < machineData.Length - 1; i++)
                {
                    buttons.Add(machineData[i].Substring(1, machineData[i].Length - 2));
                }

                List<int> voltages = new List<int>();
                String[] voltageData = voltage.Split(',');

                for (int i = 0; i < voltageData.Length; i++)
                {
                    voltages.Add(int.Parse(voltageData[i]));
                }

                MachineKey machine = new MachineKey(output, buttons, voltages, voltage);
                machines.Add(machine);
            }

            if (cbMinPresses.Checked)
            {
                // Part #1
                foreach (MachineKey machine in machines)
                {
                    totalPresses += processButtons(machine);
                }
            }
            else
            {
                // Part #2
                foreach (MachineKey machine in machines)
                {
                    totalPresses += processVoltageButtons(machine);
                }
            }

            lblResult.Text = "The total number of presses is " + totalPresses;
            Debug.WriteLine(lblResult.Text);
        }

        // Part #2 -- Not completed
        protected int processVoltageButtons(MachineKey machine)
        {
            int totalMachinePresses = 0;

            String[] desiredOutputString = machine.voltageOutput.Split(',');
            int[] desiredOutput = new int[desiredOutputString.Length];

            for (int i = 0; i< desiredOutputString.Length; i++)
            {
                desiredOutput[i] = int.Parse(desiredOutputString[i]);
            }

            int voltageCount = machine.voltage.Count;

            List<String> buttons = machine.buttons;

            int[] currentOutput = new int[voltageCount];

            for (int i = 0; i < voltageCount; i++)
            {
                currentOutput[i] = 0;
            }

            findMinimumVoltagePresses(desiredOutput, currentOutput, buttons, 0, ref machine, 0);

            totalMachinePresses = machine.minimumVoltagePresses;

            return totalMachinePresses;
        }

        // Part #2 -- Not completed
        protected void findMinimumVoltagePresses(int[] desiredOutput, int[] currentOutput, List<String> buttons, int buttonIndex, ref MachineKey machine, int buttonPresses)
        {
            String[] currentButton = buttons[buttonIndex].Split(',');
            Boolean doneLooking = false;

            if (buttonIndex != buttons.Count - 1)
            {
                if (isCorrectOutput(currentOutput, desiredOutput))
                {
                    machine.setMinimumVoltagePresses(buttonPresses);
                    doneLooking = true;
                }
                else
                {
                    if (!isTooHigh(currentOutput, desiredOutput))
                    {
                        int[] nextOutput = new int[currentOutput.Length];
                        Array.Copy(currentOutput, nextOutput, nextOutput.Length);

                        findMinimumVoltagePresses(desiredOutput, nextOutput, buttons, buttonIndex + 1, ref machine, buttonPresses);
                    }
                    else
                    {
                        doneLooking = true;
                    }
                }
            }
            else
            {
                if (isCorrectOutput(currentOutput, desiredOutput))
                {
                    machine.setMinimumVoltagePresses(buttonPresses);
                    doneLooking = true;
                }
            }

            if (!doneLooking)
            {
                for (int buttonCount = 0; buttonCount < machine.getMaxVoltage(); buttonCount++)
                {
                    foreach (String buttonPress in currentButton)
                    {
                        int location = int.Parse(buttonPress);

                        currentOutput[location]++;
                    }

                    buttonPresses++;

                    if (buttonIndex == buttons.Count - 1)
                    {
                        if (isCorrectOutput(currentOutput, desiredOutput))
                        {
                            machine.setMinimumVoltagePresses(buttonPresses);
                            break;
                        }
                        else if (isTooHigh(currentOutput, desiredOutput))
                        {
                            break;
                        }
                    }
                    else
                    {
                        if (isCorrectOutput(currentOutput, desiredOutput))
                        {
                            machine.setMinimumVoltagePresses(buttonPresses);
                            break;
                        }
                        else
                        {
                            if (!isTooHigh(currentOutput, desiredOutput))
                            {
                                int[] nextOutput = new int[currentOutput.Length];
                                Array.Copy(currentOutput, nextOutput, nextOutput.Length);

                                findMinimumVoltagePresses(desiredOutput, nextOutput, buttons, buttonIndex + 1, ref machine, buttonPresses);
                            }
                            else
                            {
                                break;
                            }
                        }
                    }
                }
            }
        }

         // Part #2 -- Not completed
        protected Boolean isCorrectOutput(int[] currentOutput, int[] desiredOutput)
        {
            Boolean isCorrect = true;

            for (int i = 0; i < currentOutput.Length; i++)
            {
                if (currentOutput[i] != desiredOutput[i])
                {
                    isCorrect = false;
                    break;
                }
            }

            return isCorrect;
        }

        // Part #2 -- Not completed
        protected Boolean isTooHigh(int[] currentOutput, int[] desiredOutput)
        {
            Boolean isTooHigh = false;

            for (int i = 0; i < currentOutput.Length; i++)
            {
                if (currentOutput[i] > desiredOutput[i])
                {
                    isTooHigh = true;
                    break;
                }
            }

            return isTooHigh;
        }

        // Part #1
        protected int processButtons(MachineKey machine)
        {
            int totalMachinePresses = 0;

            String desiredOutput = machine.output.Substring(1, machine.output.Length - 2);

            List<String> buttons = machine.buttons;

            String currentOutput = "";

            for (int i = 0; i < desiredOutput.Length; i++)
            {
                currentOutput = currentOutput + ".";
            }

            findMinimumPresses(desiredOutput, currentOutput, buttons, 0, ref machine, 0);

            totalMachinePresses = machine.minimumPresses;

            return totalMachinePresses;
        }

        // Part #1
        protected void findMinimumPresses(String desiredOutput, String currentOutput, List<String> buttons, int buttonIndex, ref MachineKey machine, int buttonPresses)
        {
            String[] currentButton = buttons[buttonIndex].Split(',');

            if (buttonIndex != buttons.Count - 1)
            {
                findMinimumPresses(desiredOutput, currentOutput, buttons, buttonIndex + 1, ref machine, buttonPresses);
            }
            else 
            {
                if (currentOutput == desiredOutput)
                {
                    machine.setMinimumPresses(buttonPresses);
                }
            }

            foreach (String buttonPress in currentButton)
            {
                int location = int.Parse(buttonPress);

                String firstHalfOutput = currentOutput.Substring(0, location);
                String secondHalfOutput = currentOutput.Substring(location + 1);

                if (currentOutput.Substring(location, 1) == "#")
                {
                    currentOutput = firstHalfOutput + "." + secondHalfOutput;
                }
                else if(currentOutput.Substring(location, 1) == ".")
                {
                    currentOutput = firstHalfOutput + "#" + secondHalfOutput;
                }
            }

            if (buttonIndex != buttons.Count - 1)
            {
                findMinimumPresses(desiredOutput, currentOutput, buttons, buttonIndex + 1, ref machine, buttonPresses + 1);
            }
            else
            {
                if (currentOutput == desiredOutput)
                {
                    machine.setMinimumPresses(buttonPresses + 1);
                }
            }
        }

        public class MachineKey
        {
            public string output { get; set; }
            public List<String> buttons { get; set; }
            public List<int> voltage { get; set; }
            public int minimumPresses = -1;
            public int minimumVoltagePresses = -1;
            public string voltageOutput { get; set; }

            public MachineKey(string output, List<String> buttons, List<int> voltage, string voltageOutput)
            {
                this.output = output;
                this.buttons = buttons;
                this.voltage = voltage;
                this.voltageOutput = voltageOutput;
            }

            public void setMinimumPresses(int presses)
            {
                if (presses< minimumPresses || minimumPresses== -1)
                {
                    minimumPresses = presses;
                }
            }
            public void setMinimumVoltagePresses(int presses)
            {
                if (presses < minimumVoltagePresses || minimumVoltagePresses == -1)
                {
                    minimumVoltagePresses = presses;
                }
            }


            public int getMaxVoltage()
            {
                int maxVoltage = voltage.Max();
                return maxVoltage;
            }
        }
    }
}