using Microsoft.Ajax.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using static System.Net.Mime.MediaTypeNames;

namespace AdventOfCode
{
    public partial class Day2_2026 : Page
    {
        Hashtable shedContents = new Hashtable();

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            String instructions = contents[0];

            // This is the order the colors go in.
            string colors = "roygbv";

            // We're either using the instructions as they're passed in, or we'll re-arrange them to get the most movement.
            if (cbRearrange.Checked)
            {
                instructions = reArrangeInstructions(instructions.ToCharArray());
            }

            int totalMovement = 0;

            // Go through each instruction and count up how many spaces we need to move to get to it.
            //  The spaces are counted based on how many characters away the instruction is in the colors list, and we update the colors
            //  as we go along to keep it up-to-date with the current starting position. So, for the starting order of colors, 'g' is 3 spaces
            //  in because we start at 'r'.
            for (int characterIndex = 0; characterIndex < instructions.Length; characterIndex++)
            {
                // Grab the next instruction in the list.
                String character = instructions.Substring(characterIndex,1);

                // Add the number of spaces we need to move to the total count.
                totalMovement = totalMovement + processMovement(ref colors, character);
            }

            lblResult.Text = "The current result is " + totalMovement.ToString();
        }

        protected String reArrangeInstructions(char[] instructions)
        {
            // We ordered the characters based on how far away they are, so we'll just loop through them.
            char[] characterOrder = { 'r', 'v', 'b', 'g', 'y', 'o' };

            // We'll want to have the same size instruction list, just re-arranged.
            char[] newInstructions = new char[instructions.Length];

            // Keep track of where we are in the next list.
            int currentNewInstructionIndex = 0;

            // Loop through each character according to distance.
            for (int orderIndex = 0; orderIndex < characterOrder.Length; orderIndex++)
            {
                // Grab the current character.
                char currentChar = characterOrder[orderIndex];

                // Loop through the instructions and see how many times the current character is found, and each time it's found, add it to the new
                //  instruction list, in that order.
                foreach (char instruction in instructions)
                {
                    if (instruction == currentChar)
                    {
                        newInstructions[currentNewInstructionIndex] = instruction;
                        currentNewInstructionIndex++;
                    }
                }
            }

            // Create a new set of string instructions using the characters we re-arranged.
            return new string(newInstructions);
        }

        protected int processMovement(ref String colors, String movement)
        {
            int spaces = 0;

            // If the instruction is the same as the first character, we'll need to loop through them all, and there are six of them.
            if (colors.StartsWith(movement))
            {
                spaces = 6;
            }
            else
            {
                // See how far in the instruction is.
                spaces = colors.IndexOf(movement);

                // Peel off the first part of the colors list because we'll move that to the end so that we're now starting at the last instruction.
                String firstHalf = colors.Substring(0, spaces);
                String secondHalf = colors.Substring(spaces);

                // This is passed by reference, so we just need to update it here.
                colors = secondHalf + firstHalf;
            }

            // Send back how many spaces we moved.
            return spaces;
        }
    }
}