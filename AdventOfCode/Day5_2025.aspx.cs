using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace AdventOfCode
{
    public partial class Day5_2025 : System.Web.UI.Page
    {
        // Keep track of the number of ID's in the list that are both good and bad, just in case.
        int numExpired = 0;
        int numFresh = 0;

        // Count up the total number of available fresh ID's, even those not used.
        Int64 totalFreshIDs = 0;

        // Save the list of ranges.
        List<Range> freshRanges = new List<Range>();

        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            bool foundIDs = false;
            int lineIndex = 0;

            // Loop through ranges and add fresh ID ranges.
            while (!foundIDs)
            {
                String range = contents[lineIndex];

                // If we find a blank line, we're moving on to the next section, which is the existing ID's.
                if (range.ToString().Trim() == "")
                {
                    foundIDs = true;
                }
                else
                {
                    // Otherwise, keep adding the ranges until we find the blank line.
                    addRange(range);
                }

                lineIndex++;
            }

            // Loop through ID's and determine which are fresh.
            while (lineIndex < contents.Count)
            {
                Int64 ID = Int64.Parse(contents[lineIndex]);
                
                // Compare against the ranges added above.
                if (isFresh(ID))
                {
                    numFresh++;
                }
                else
                {
                    numExpired++;
                }

                lineIndex++;
            }

            lblResult.Text = "The total of fresh products is " + numFresh + " and the number of expired products is " + numExpired + ". ";

            // If we also need the total of the fresh ID's available, add them up next.
            if (cbCountIDs.Checked)
            {
                addAllIDsInRanges(freshRanges);

                lblResult.Text += "The number of fresh ID's that exist are " + totalFreshIDs.ToString();
            }
            
        }

        // Create a new range oblect for each range found in the list so we can use them later.
        protected void addRange(String range)
        {
            String[] rangeValues = range.Split('-');

            Range newRange = new Range(Int64.Parse(rangeValues[0]), Int64.Parse(rangeValues[1]));

            freshRanges.Add(newRange);
        }
        
        // Check each range to see if the ID falls between it.
        protected bool isFresh(Int64 ID)
        {
            foreach (Range range in freshRanges)
            {
                if (ID >= range.rangeStart && ID <= range.rangeEnd)
                {
                    return true;
                }
            }

            return false;
        }

        // Add up how many fresh ID's are available.
        protected void addAllIDsInRanges(List<Range> ranges)
        {
            // Sort the list so that it is arranged by range start value.
            List<Range> sortedRanges = ranges.OrderBy(r => r.rangeStart).ThenBy(r => r.rangeEnd).ToList();

            // Keep track of the largest one we've found so far, so that if we find one that falls before it, we can ignore it.
            Int64 largestRangeEnd = 0;

            foreach (Range range in sortedRanges)
            {
                Int64 rangeStart = range.rangeStart;
                Int64 rangeEnd = range.rangeEnd;

                Int64 rangeDifference = 0;

                // If we've encountered a starting value that comes before the last ending value, make sure we calculate the offset so we don't include them twice.
                if (rangeStart <= largestRangeEnd)
                {
                    // Check that the range end is also past the largest found value because, if it's not, we can just ignore it because it's already been added.
                    if (rangeEnd > largestRangeEnd)
                    {
                        // Figure out how many have already been added.
                        Int64 overlap = largestRangeEnd - rangeStart + 1;

                        // Calculate the total number of ID's in the range without the ones already added.
                        rangeDifference = rangeEnd - rangeStart + 1 - overlap;
                    }
                }
                else
                {
                    // Just calculate the number of ID's in the range, since it's past the largest one we've seen so far.
                    rangeDifference = rangeEnd - rangeStart + 1;
                }

                // Add the total new ranges.
                totalFreshIDs += rangeDifference;

                // If this is the largest range we've encountered, save it.
                if (rangeEnd > largestRangeEnd)
                {
                    largestRangeEnd = rangeEnd;
                }
            }
        }


        // Use this to keep track of the ranges
        public class Range
        {
            public Int64 rangeStart { get; set; }
            public Int64 rangeEnd { get; set; }

            public Range(Int64 start, Int64 end)
            {
                rangeStart = start;
                rangeEnd = end;
            }
        }
    }
}