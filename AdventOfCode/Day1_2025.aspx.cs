using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode
{
    public partial class Day1_2025 : Page
    {
        int currentIndex = 0;
        int atZero = 0;
        int passedZero = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Start at 50 by default
            currentIndex = 50;
        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);
            
            // Check if anyone entered a different starting index than 50.
            currentIndex = int.Parse(currentIndex.ToString());

            foreach (String content in contents)
            {
                String direction = content.Substring(0, 1);
                int clicks = int.Parse(content.Substring(1));

                // Move the safe dial the specified number of clicks in the correct direction
                for (int click  = 0; click < clicks; click++)
                {
                    processClick(direction);
                }

                // Check if we're currently at zero.
                if (currentIndex == 0)
                {
                    atZero++;
                }
            }

            lblResult.Text = "The current index is " + currentIndex + " and we were at zero " + atZero + " times. We also passed zero " + passedZero + " times.";
        }

        // Move the safe dial one click in specified direction, left or right, and keep track of how many times it passes zero.
        protected void processClick(String direction)
        {
            int add = 0;

            if (direction == "L")
            {
                add = -1;
            }   
            else if (direction == "R")
            {
                add = 1;
            }

            if (currentIndex == 0 && add == -1)
            {
                currentIndex = 99;
            }
            else if (currentIndex == 99 && add == 1)
            {
                currentIndex = 0;
            }
            else
            {
                currentIndex += add;
            }

            if (currentIndex == 0)
            {
                passedZero++;
            }
        }
    }
}