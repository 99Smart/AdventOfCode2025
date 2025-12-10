using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace AdventOfCode
{
    public partial class Day4_2025 : System.Web.UI.Page
    {
        int accessibleRolls = 0;
        char[,] paperDiagram;

        int numRows = 0;
        int numCols = 0;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            numRows = contents.Count;
            numCols = contents[0].Length;

            paperDiagram = new char[numRows, numCols];

            // Create a 2 dimensional array of characters representing the diagram.
            for (int row = 0; row < contents.Count; row++)
            {
                String content = contents[row];
                char[] rolls = content.ToCharArray();

                for (int col = 0; col < rolls.Length; col++)
                {
                    paperDiagram[row, col] = rolls[col];
                }
            }

            // Check if we want to continously remove and keep re-checking for more accessible rolls.
            Boolean removeRolls = cbContinuouslyRemove.Checked;

            int rollsRemoved = -1;

            // Continously check for more accessible rolls until we stop removing any.
            while (rollsRemoved != 0)
            {
                // This function only returns something if we send in true. Otherwise, if we send in false, it will return zero, causing it to only be called once.
                rollsRemoved = countAccessibleRolls(removeRolls);
            }

            lblResult.Text = "The total number of rolls accessible is " + accessibleRolls;
        }

        protected int countAccessibleRolls(Boolean removeRolls)
        {
            int rollsRemoved = 0;

            // Check every single position in the grid.
            for (int row = 0;row < numRows; row++)
            {
                for (int col = 0; col < numCols; col++)
                {
                    // Check each location with a "roll".
                    if (paperDiagram[row, col] == '@')
                    {
                        // If it's accessible, count that roll as accessible.
                        if (isAccessible(row, col))
                        {
                            accessibleRolls++;

                            // If we're continously removing the rolls, mark it with an X so that the next time through, we'll be able to remove another one.
                            if (removeRolls)
                            {
                                paperDiagram[row, col] = 'X';
                                rollsRemoved++;
                            }
                        }
                    }
                }
            }

            // Return how many were removed this pass through so we know if it's useful to keep looking.
            return rollsRemoved;
        }

        private Boolean isAccessible(int rollRow, int rollCol)
        {
            Boolean isAccessible = true;

            int rollsFound = 0;

            Boolean hasRowAbove = false;
            Boolean hasRowBelow = false;
            Boolean hasColToLeft = false;
            Boolean hasColToRight = false;

            // We need to check the 8 surrounding positions around the rolls.
            if (rollRow > 0)
            {
                hasRowAbove = true;
            }

            if (rollRow < numRows - 1)
            {
                hasRowBelow = true;
            }

            if (rollCol > 0)
            {
                hasColToLeft = true;
            }

            if (rollCol < numCols - 1)
            {
                hasColToRight = true;
            }

            // Check the three positions in the column to the left of the roll.
            if (hasColToLeft)
            {
                if (hasRowAbove)
                {
                    if (paperDiagram[rollRow - 1, rollCol - 1] == '@')
                    {
                        rollsFound++;
                    }
                }

                if (paperDiagram[rollRow, rollCol - 1] == '@')
                {
                    rollsFound++;
                }

                if (hasRowBelow)
                {
                    if (paperDiagram[rollRow + 1, rollCol - 1] == '@')
                    {
                        rollsFound++;
                    }
                }
            }

            // Check the cell directly above the roll.
            if (hasRowAbove)
            {
                if (paperDiagram[rollRow - 1, rollCol] == '@')
                {
                    rollsFound++;
                }
            }

            // Check the cell directly below the roll.
            if (hasRowBelow)
            {
                if (paperDiagram[rollRow + 1, rollCol] == '@')
                {
                    rollsFound++;
                }
            }

            // Check the three positions in the column to the right of the roll.
            if (hasColToRight)
            {
                if (hasRowAbove)
                {
                    if (paperDiagram[rollRow - 1, rollCol + 1] == '@')
                    {
                        rollsFound++;
                    }
                }

                if (paperDiagram[rollRow, rollCol + 1] == '@')
                {
                    rollsFound++;
                }

                if (hasRowBelow)
                {
                    if (paperDiagram[rollRow + 1, rollCol + 1] == '@')
                    {
                        rollsFound++;
                    }
                }
            }

            // A roll is accessible if fewer than four rolls are surrounding it.
            if (rollsFound >= 4)
            {
                isAccessible = false;
            }

            return isAccessible;
        }

    }
}