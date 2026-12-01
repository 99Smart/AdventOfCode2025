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
    public partial class Day9_2025 : System.Web.UI.Page
    {
        List<Coordinate> coordinates= new List<Coordinate>();
        
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);

            foreach (String line in contents)
            {
                String[] coordinateArray = line.Split(',');

                Coordinate coordinate = new Coordinate(Int64.Parse(coordinateArray[0]), Int64.Parse(coordinateArray[1]));
            
                coordinates.Add(coordinate);
            }

            Int64 largestArea = calculateLargestRectangle();

            lblResult.Text = "The largest possible area is " + largestArea;
        }

        protected Int64 calculateLargestRectangle()
        {
            Int64 largestArea = 0;

            largestArea = FindLargestArea();

            return largestArea;
        }

        protected Int64 FindLargestArea()
        {
            Int64 largestArea = 0;

            List<Coordinate> orderedXCoordinate = coordinates.OrderBy(x => x.x).OrderBy(y => y.y).ToList();
            List<Coordinate> orderedYCoordinate = coordinates.OrderBy(x => x.y).OrderBy(y => y.x).ToList();

            for (int indexX = 0; indexX < orderedXCoordinate.Count - 1; indexX++)
            {
                Coordinate currentCoordinate = orderedXCoordinate[indexX];

                for (int indexY = 0; indexY < orderedYCoordinate.Count - 1; indexY++)
                {
                    Coordinate comparedCoordinate = orderedYCoordinate[indexY];

                    if (currentCoordinate.x != comparedCoordinate.x && currentCoordinate.y != comparedCoordinate.y)
                    {
                        Int64 length = currentCoordinate.x - comparedCoordinate.x;
                        Int64 height = currentCoordinate.y - comparedCoordinate.y;

                        if (length<0)
                        {
                            length = length * (-1);
                        }

                        if (height < 0)
                        {
                            height = height * (-1);
                        }

                        length = length + 1;
                        height = height + 1;

                        Int64 area = length * height;

                        if (largestArea< area)
                        {
                            largestArea = area;
                        }
                    }
                }
            }
            
            return largestArea;
        }


        protected Int64 CalculateLargestLeftToRight()
        {
            Int64 largestArea = 0;

            Coordinate firstCommonStart = null;
            Coordinate firstCommonEnd = null;

            int firstCommonStartIndexX = -1;
            int firstCommonStartIndexY = -1;
            int firstCommonEndIndexX = -1;
            int firstCommonEndIndexY = -1;

            List<Coordinate> orderedXCoordinate = coordinates.OrderBy(x => x.x).ThenBy(y => y.y).ToList();
            List<Coordinate> orderedYCoordinate = coordinates.OrderBy(x => x.y).ThenBy(y => y.x).ToList();

            for (int indexX = 0; indexX < orderedXCoordinate.Count - 1; indexX++)
            {
                Coordinate currentCoordinate = orderedXCoordinate[indexX];

                for (int indexY = 0; indexY < orderedYCoordinate.Count - 1; indexY++)
                {
                    Coordinate comparedCoordinate = orderedYCoordinate[indexY];

                    if (currentCoordinate.x == comparedCoordinate.x && currentCoordinate.y == comparedCoordinate.y)
                    {
                        if (firstCommonStartIndexX == -1 && firstCommonStartIndexY == -1)
                        {
                            firstCommonStartIndexX = indexX;
                            firstCommonStartIndexY = indexY;

                            firstCommonStart = currentCoordinate;

                            break;
                        }
                    }
                }
            }

            for (int indexX = orderedXCoordinate.Count - 1; indexX >= 0; indexX--)
            {
                Coordinate currentCoordinate = orderedXCoordinate[indexX];

                for (int indexY = orderedYCoordinate.Count - 1; indexY >= 0; indexY--)
                {
                    Coordinate comparedCoordinate = orderedYCoordinate[indexY];

                    if (currentCoordinate.x == comparedCoordinate.x && currentCoordinate.y == comparedCoordinate.y)
                    {
                        if (firstCommonEndIndexX == -1 && firstCommonEndIndexY == -1)
                        {
                            firstCommonEndIndexX = indexX;
                            firstCommonEndIndexY = indexY;

                            firstCommonEnd = currentCoordinate;

                            break;
                        }
                    }
                }
            }

            Int64 length = firstCommonStart.x - firstCommonEnd.x;
            Int64 height = firstCommonStart.y - firstCommonEnd.y;

            largestArea = length * height;

            return largestArea;
        }

        public class Coordinate
        {
            public Int64 x { get; set; }
            public Int64 y { get; set; }

            public Coordinate(Int64 x, Int64 y)
            {
                this.x = x;
                this.y = y;
            }
        }
    }
}