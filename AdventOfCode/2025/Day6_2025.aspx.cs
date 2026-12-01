using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using WebGrease.Extensions;

namespace AdventOfCode
{
    public partial class Day6_2025 : System.Web.UI.Page
    {
        Int64 grandTotal = 0;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            if (cbTopToBottom.Checked)
            {
                readTopToBottom(contents);
            }
            else
            {
                readLeftToRight(contents);
            }

            lblResult.Text = "The grand total is " + grandTotal.ToString();
        }

        // This reads the amounts from left to right, so each amount is found entirely on one line.
        protected void readLeftToRight(List<String> contents)
        {
            List<String[]> mathematicalInputs = new List<String[]>();

            foreach (String content in contents)
            {
                String[] values = content.Split(new char[0], StringSplitOptions.RemoveEmptyEntries);

                mathematicalInputs.Add(values);
            }

            String[] operators = mathematicalInputs[mathematicalInputs.Count - 1];

            for (int op = 0; op < operators.Length; op++)
            {
                String currentOperator = operators[op];
                Int64 total = Int64.Parse(mathematicalInputs[0][op]);

                // Make sure to exclude the operator row
                for (int value = 1; value < mathematicalInputs.Count - 1; value++)
                {
                    Int64 currentValue = Int64.Parse(mathematicalInputs[value][op]);

                    if (currentOperator == "*")
                    {
                        total = total * currentValue;
                    }
                    else if (currentOperator == "+")
                    {
                        total = total + currentValue;
                    }
                    else if (currentOperator == "-")
                    {
                        total = total - currentValue;
                    }
                    else if (currentOperator == "/")
                    {
                        total = total / currentValue;
                    }
                }

                grandTotal += total;
            }
        }

        // This reads the amounts from top to bottom, meaning that each digit is on a separate line.
        protected void readTopToBottom(List<String> contents)
        {
            List<char[]> mathematicalInputs = new List<char[]>();
            int maxIndex = -1;
            // Start the grand total as zero to avoid starting it at negative one and having it be off by one.
            grandTotal = 0;

            // Each number has a character on a different line, so we'll split everything up into char arrarys.
            foreach (String content in contents)
            {
                char[] characters = content.ToCharArray();

                // Figure out the largest possible index. We'll be looping through until this point later.
                if (characters.Length > maxIndex)
                {
                    maxIndex = characters.Length;
                }

                mathematicalInputs.Add(characters);
            }

            // Get the string that contains the operators.
            char[] operators = mathematicalInputs[mathematicalInputs.Count - 1];
            char currentOperator = ' ';

            Int64 total = -1;
            Int64 currentValue = 0;

            for (int index = 0; index <= maxIndex; index++)
            {
                char nextOperator = ' '; 
                   
                // Make sure this line has the index specified before grabbing it
                if (operators.Length > index)
                {
                    nextOperator = operators[index];
                }

                // We're starting a new set each time we find an operand.
                if (nextOperator != ' ')
                {
                    currentOperator = nextOperator;

                    // Only add in the total if we've actually found one.
                    if (total > 0)
                    {
                        grandTotal += total;
                    }

                    // This helps us signify that we don't have an amount total, yet.
                    total = -1;
                }

                // We'll be adding each digit to this string.
                String amountString = "";

                // Go through each row, except the operand row, and add each digit to the string to create the number.
                for (int row = 0; row < mathematicalInputs.Count-1; row++)
                {
                    if (mathematicalInputs[row].Length > index)
                    {
                        amountString = amountString + mathematicalInputs[row][index];
                    }
                }

                // Only parse it if it actually has something there.
                if (amountString.ToString().Trim() != "")
                {
                    // Parse out this column's amount.
                    currentValue = Int64.Parse(amountString.ToString());

                    // If this is the first item in the sequence, there's not to add or multiply against, yet, so just set it as the first number.
                    if (total == -1)
                    {
                        total = currentValue;
                    }
                    else
                    {
                        // If it's not the first item in the sequence, process it by adding/multiplying/etc. it to the last amount.
                        if (currentOperator == '*')
                        {
                            total = total * currentValue;
                        }
                        else if (currentOperator == '+')
                        {
                            total = total + currentValue;
                        }
                        else if (currentOperator == '-')
                        {
                            total = total - currentValue;
                        }
                        else if (currentOperator == '/')
                        {
                            total = total / currentValue;
                        }
                    }
                }
            }

            // Keeping a running total.
            grandTotal += total;
        }
    }
}