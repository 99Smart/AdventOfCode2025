using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using WebGrease.Extensions;

namespace AdventOfCode
{
    public partial class Day7_2025 : System.Web.UI.Page
    {
        char[,] beamDiagram;

        int numRows = 0;
        int numCols = 0;

        int startRow = -1;
        int startCol = -1;

        int beamSplits = 0;
        int pathsTaken = 0;

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            numRows = contents.Count;
            numCols = contents[0].Length;

            beamDiagram = new char[numRows, numCols];

            // Create a 2 dimensional array of characters representing the diagram.
            for (int row = 0; row < contents.Count; row++)
            {
                String content = contents[row];
                char[] rolls = content.ToCharArray();

                for (int col = 0; col < rolls.Length; col++)
                {
                    beamDiagram[row, col] = rolls[col];
                }
            }

            findStartingPosition(beamDiagram);

            // Check if we need to count the number of distinct paths taken.
            if (cbTimelines.Checked)
            {
                processNextCell(beamDiagram, startRow + 1, startCol);

                lblResult.Text = "The beam was split " + beamSplits + " times.The beam could take " + pathsTaken + " different paths.";
            }
            // If we're just splitting the beams instead of redirecting, split the beams.
            else
            {
                addInBeamsDoublePath(beamDiagram);

                lblResult.Text = "The beam was split " + beamSplits + " times. We ended up with " + pathsTaken + " different beams.";
            }
        }

        // Handle if we're redirecting the beams.
        private void processNextCell(char[,] diagram, int row, int col)
        {
            if (diagram[row, col] == '^' && diagram[row - 1, col] == '|')
            {
                if (col > 0)
                {
                    diagram[row, col - 1] = '|';
                    diagram[row + 1, col - 1] = '|';
                    //pathsTaken++;

                    if (row + 2 < numRows)
                    {
                        processNextCell(diagram, row + 2, col - 1);
                    }
                }

                if (col < numCols - 1)
                {
                    diagram[row, col + 1] = '|';
                    diagram[row + 1, col + 1] = '|';
                    //pathsTaken++;

                    if (row + 2 < numRows)
                    {
                        processNextCell(diagram, row + 2, col + 1);
                    }
                }

                beamSplits++;
            }
            else if (diagram[row, col] == '|')
            {
                if (row < numRows -1)
                {
                    if (diagram[row + 1, col] == '.')
                    {
                        diagram[row + 1, col] = '|';
                    }

                    processNextCell(diagram, row + 1, col);
                }
            }

            if (row == numRows - 2)
            {
                pathsTaken++;
            }
        }

        //// Try running both the left and right paths 
        //private void processSplitter(char[,] diagram, int row, int col, char direction)
        //{
        //    int newCol = col;

        //    if (direction == 'L')
        //    {
        //        if (col > 0)
        //        {
        //            newCol = col - 1;

        //            diagram[row + 1, newCol] = '|';
        //        }
        //        else
        //        {
        //            newCol = -1;
        //        }
        //    }
        //    else if (direction == 'R')
        //    {
        //        if (col < numCols - 1)
        //        {
        //            newCol = col + 1;

        //            diagram[row + 1, newCol] = '|';
        //        }
        //        else
        //        {
        //            newCol = -1;
        //        }
        //    }

        //    pathsTaken++;

        //    if (row < numRows - 1 && newCol != -1)
        //    {
        //        addInBeams(diagram, row + 1, newCol);
        //    }
        //}

        // Handle if we're actually splitting the beam.
        private void addInBeamsDoublePath(char[,] diagram)
        {
            int row = 1;
            int col = 0;

            for (row = 1; row < numRows -1; row++)
            {
                for (col = 0; col < numCols; col++)
                {
                    // If a splitter has a beam above it, split it.
                    if (diagram[row, col] == '^' && diagram[row - 1, col] == '|')
                    {
                        processSplitterDoublePath(ref diagram, row, col);

                        beamSplits++;
                    }
                    else if (diagram[row, col] == '|')
                    {
                        if (diagram[row + 1, col] == '.')
                        {
                            diagram[row + 1, col] = '|';
                        }
                    }
                }
            }

            countUpPaths(diagram);
        }

        // Add a beam before and after the splitter columns one row below.
        private void processSplitterDoublePath(ref char[,] diagram, int row, int col)
        {
            if (col > 0)
            {
                diagram[row, col - 1] = '|';

                if (diagram[row + 1, col - 1] != '|')
                {
                    diagram[row + 1, col - 1] = '|';
                }
            }

            if (col < numCols - 1)
            {
                diagram[row, col + 1] = '|';

                if (diagram[row + 1, col + 1] != '|')
                {
                    diagram[row + 1, col + 1] = '|';
                }
            }
        }

        private void findStartingPosition(char[,] diagram)
        {
            // Figure out where the S is.
            for (int col=0;  col < numCols-1; col++)
            {
                if (diagram[0, col] == 'S')
                {
                    startCol = col;
                    startRow = 0;
                }
            }

            // Add the first beam.
            if (numRows > startRow)
            {
                diagram[startRow + 1, startCol] = '|';
            }

            return;
        }

        private void countUpPaths(char[,] diagram)
        {
            int row = 1;
            int col = 0;

            for (row = 3; row < numRows; row += 2)
            {
                for (col = 0; col < numCols; col++)
                {
                    if (diagram[row, col] == '|')
                    {
                        pathsTaken++;
                    }
                }
            }
        }
    }
}