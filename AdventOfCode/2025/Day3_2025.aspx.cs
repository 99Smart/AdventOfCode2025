using Antlr.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AdventOfCode
{
    public partial class Day3_2025 : System.Web.UI.Page
    {
        Int64 batteryTotal = 0;
        int numDigits = 2;

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);
            batteryTotal = 0;

            // Check how many batteries to turn on. We'll do 2 by default.
            numDigits = int.Parse(txtNumBatteries.Text);

            // Get the maximum possible voltages.
            processBatteries(contents);

            lblResult.Text = "The battery total is " + batteryTotal;
        }

        // Get the maximum voltage.
        protected void processBatteries(List<String> contents)
        {
            // Go through each battery bank to find the highest combination.
            foreach (String battery in contents)
            {
                // Keep a list of the positions in the string that we'll want to parse out. Use a list to make sorting easier.
                List<int> positions = new List<int>();

                // Find the highest positions we can use.
                findHighestBattery(battery, numDigits, 0, ref positions);

                // Re-order the list and sort by position so we can add them sequentially.
                List<int> orderedPositions = positions.OrderBy(x => x).ToList();

                String highestBattery = "";

                // Add each battery digit to create the maximum voltage.
                foreach (int character in orderedPositions)
                {
                    String batteryDigit = battery.Substring(character, 1);

                    highestBattery += batteryDigit;
                }

                // Parse the number we created.
                Int64 largestBattery = Int64.Parse(highestBattery);

                // Keep a running total of the voltages found.
                batteryTotal += largestBattery;
            }
        }

        protected void findHighestBattery(String battery, int numDigits, int offset, ref List<int> positions)
        {
            int largestIndex = getLargestPosition(battery) + offset;

            positions.Add(largestIndex);

            // Split up the battery string into the before and after sections for what we found as the largest.
            String firstHalf = battery.Substring(0, largestIndex - offset);
            String secondHalf = battery.Substring(largestIndex - offset + 1);

            // Start looking in the second half because anything after the largest number will give us a bigger value than the first half.
            if (secondHalf != "")
            {
                // Make sure we still need to look for more indexes. If we don't, exit the function
                if (positions.Count < numDigits)
                {
                    findHighestBattery(secondHalf, numDigits, largestIndex + 1, ref positions);
                }
                else
                {
                    return;
                }
            }
           
            // If we still haven't found enough digits to turn on, start looking through the first half.
            if (firstHalf != "")
            {
                // Make sure we still need to look for more indexes. If we don't, exit the function
                if (positions.Count < numDigits)
                {
                    findHighestBattery(firstHalf, numDigits, offset, ref positions);
                }
                else
                {
                    return;
                }
            }
        }

        // Return the position of the largest digit found in the string.
        protected int getLargestPosition(String battery)
        {
            int index = 9;
            int largestIndex = -1;

            // Keep looping through starting with the largest digit and find the largest you can.
            while (index >= 0)
            {
                // If you found the digit, grab the index of it.
                if (battery.IndexOf(index.ToString()) > -1)
                {
                    largestIndex = battery.IndexOf(index.ToString());

                    // We're done looking, so exit the function and send back the index.
                    return largestIndex;
                }

                index--;
            }
            
            // Return -1 if we didn't find anything, for whatever reason.
            return largestIndex;
        }

    }
}