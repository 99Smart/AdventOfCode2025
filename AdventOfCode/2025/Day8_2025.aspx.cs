using Antlr.Runtime;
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
    public partial class Day8_2025 : System.Web.UI.Page
    {

        Dictionary<int, JunctionBox> junctionBoxes= new Dictionary<int, JunctionBox>();
        List<SingleCircuit> circuits = new List<SingleCircuit>();
        List<SingleCircuit> circuits2 = new List<SingleCircuit>();
        int numConnections = 0;

        List<Circuit> allCircuits = new List<Circuit>();

        List<BoxDistance> allBoxDistances = new List<BoxDistance>();

        protected void Page_Load(object sender, EventArgs e)
        {

        }
        protected void btnUploadFullClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);
            int numBoxes = contents.Count;
            int currentID = 0;

            // Check if anyone entered a different starting index than 50.
            numConnections = int.Parse(txtConnections.Text.ToString());

            foreach (String junction in contents)
            {
                String[] coordinates = junction.Split(',');

                if (coordinates.Length >= 3)
                {
                    JunctionBox box = new JunctionBox(Int64.Parse(coordinates[0]), Int64.Parse(coordinates[1]), Int64.Parse(coordinates[2]), numBoxes, currentID);
                    junctionBoxes.Add(currentID, box);
                }

                currentID++;
            }

            foreach (JunctionBox box in junctionBoxes.Values)
            {
                for (int i = 0; i < numBoxes; i++)
                {
                    if (i != box.id)
                    {
                        JunctionBox boxToCompare = junctionBoxes[i];

                        Int64 distance = calculateDistance(box.x, boxToCompare.x, box.y, boxToCompare.y, box.z, boxToCompare.z);

                        BoxDistance boxDistance = new BoxDistance(boxToCompare.id, box.id, distance);

                        box.addNewBoxDistance(boxDistance);
                        allBoxDistances.Add(boxDistance);
                    }
                }
            }

            List<BoxDistance> orderedDistances = allBoxDistances.OrderBy(d => d.distance).ToList();

            int junctionBoxIndex = 0;
            int connections = 0;

            int smallestID1 = -1;
            int smallestID2 = -1;

            while (connections < numConnections || allCircuits.Count > 1)
            {
                foreach (BoxDistance distance in orderedDistances)
                {
                  
                    Boolean foundCircuit = false;
                    Circuit currentCircuit = null;
                    int addedID = -1;
                    Circuit consolidatedCircuit = null;

                    smallestID1 = distance.id;
                    smallestID2 = distance.id2;

                    foreach (Circuit circuit in allCircuits)
                    {
                        if (!foundCircuit)
                        {
                            if (circuit.contains(distance.id))
                            {
                                currentCircuit = circuit;
                                foundCircuit = true;

                                if (!circuit.contains(distance.id2))
                                {
                                    circuit.addID(distance.id2);
                                    addedID = distance.id2;

                                    connections++;
                                }
                            }
                            else if (circuit.contains(distance.id2))
                            {
                                currentCircuit = circuit;
                                foundCircuit = true;
                                if (!circuit.contains(distance.id))
                                {
                                    circuit.addID(distance.id);
                                    addedID = distance.id;

                                    connections++;
                                }
                            }
                        }
                        else if (circuit.contains(addedID))
                        {
                            consolidatedCircuit = circuit;
                            currentCircuit.addID(consolidatedCircuit.getIDs());
                        }
                    }

                    if (consolidatedCircuit != null)
                    {
                        allCircuits.Remove(consolidatedCircuit);
                    }

                    if (!foundCircuit)
                    {
                        Circuit newCircuit = new Circuit();
                        newCircuit.addID(distance.id);
                        newCircuit.addID(distance.id2);

                        allCircuits.Add(newCircuit);

                        connections++;
                    }

                    junctionBoxIndex++;
                }
            }

            //while (connections < numConnections || allCircuits.Count > 1)
            //{
            //    Int64 smallestDistance = -1;

            //    foreach (JunctionBox box in junctionBoxes.Values)
            //    {
            //        foreach (BoxDistance distance in box.getDistances())
            //        {
            //            if (distance.distance < smallestDistance || smallestDistance == -1)
            //            {
            //                smallestDistance = distance.distance;
            //                smallestID1 = distance.id;
            //                smallestID2 = box.id;

            //                Boolean foundCircuit = false;
            //                Circuit currentCircuit = null;
            //                int addedID = -1;
            //                Circuit consolidatedCircuit = null;

            //                foreach (Circuit circuit in allCircuits)
            //                {
            //                    if (!foundCircuit)
            //                    {
            //                        if (circuit.contains(smallestID1))
            //                        {
            //                            currentCircuit = circuit;
            //                            foundCircuit = true;

            //                            if (!circuit.contains(smallestID2))
            //                            {
            //                                circuit.addID(smallestID2);
            //                                addedID = smallestID2;

            //                                connections++;
            //                            }
            //                        }
            //                        else if (circuit.contains(smallestID2))
            //                        {
            //                            currentCircuit = circuit;
            //                            foundCircuit = true;
            //                            if (!circuit.contains(smallestID1))
            //                            {
            //                                circuit.addID(smallestID1);
            //                                addedID = smallestID1;

            //                                connections++;
            //                            }
            //                        }
            //                    }
            //                    else if (circuit.contains(addedID))
            //                    {
            //                        consolidatedCircuit = circuit;
            //                        currentCircuit.addID(consolidatedCircuit.getIDs());
            //                    }
            //                }

            //                if (consolidatedCircuit != null)
            //                {
            //                    allCircuits.Remove(consolidatedCircuit);
            //                }

            //                if (!foundCircuit)
            //                {
            //                    Circuit newCircuit = new Circuit();
            //                    newCircuit.addID(smallestID1);
            //                    newCircuit.addID(smallestID2);

            //                    allCircuits.Add(newCircuit);

            //                    connections++;
            //                }

            //                junctionBoxIndex++;
            //            }
            //        }

            //    }
            //}

            JunctionBox box1 = junctionBoxes[smallestID1];
            JunctionBox box2 = junctionBoxes[smallestID2];

            Int64 circuitDistance = box1.x * box2.x;

            lblResult.Text = "We added " + junctionBoxes.Count + " boxes. The circuit distance is " + circuitDistance + ".";
            Debug.WriteLine(circuitDistance);
        }

        protected void btnUploadClick(object sender, EventArgs e)
        {
            List<String> contents = Utilities.getFileContents(fileInput);
            int numBoxes = contents.Count;
            int currentID = 0;

            // Check if anyone entered a different starting index than 50.
            numConnections = int.Parse(txtConnections.Text.ToString());

            foreach (String junction in contents)
            {
                String[] coordinates = junction.Split(',');

                if (coordinates.Length >= 3 )
                {
                    JunctionBox box = new JunctionBox(Int64.Parse(coordinates[0]), Int64.Parse(coordinates[1]), Int64.Parse(coordinates[2]), numBoxes, currentID);
                    junctionBoxes.Add(currentID, box);
                }

                currentID++;
            }

            foreach (JunctionBox box in junctionBoxes.Values)
            {
                for (int i = 0; i < numBoxes; i++)
                {
                    if (i != box.id)
                    {
                        JunctionBox boxToCompare = junctionBoxes[i];

                        Int64 distance = calculateDistance(box.x, boxToCompare.x, box.y, boxToCompare.y, box.z, boxToCompare.z);

                        BoxDistance boxDistance = new BoxDistance(boxToCompare.id, box.id, distance);

                        box.addNewBoxDistance(boxDistance);
                        allBoxDistances.Add(boxDistance);
                    }
                }
            }

            int junctionBoxIndex = 0;

            while (circuits.Count < numConnections)
            {
                Int64 smallestDistance = -1;
                int smallestID1 = -1;
                int smallestID2 = -1;

                JunctionBox box1;
                JunctionBox box2;

                foreach (JunctionBox box in junctionBoxes.Values)
                {
                   foreach (BoxDistance distance in box.getDistances())
                    {
                        if (distance.distance <  smallestDistance || smallestDistance == -1)
                        {
                            smallestDistance = distance.distance;
                            smallestID1 = distance.id;
                            smallestID2 = box.id;
                        }
                    }

                    SingleCircuit circuit = new SingleCircuit(smallestID1, smallestID2);
                    circuits.Add(circuit);

                    junctionBoxIndex++;

                    if (circuits.Count >= numConnections)
                    {
                        break;
                    }
                }
            }
            
            List<BoxDistance> sortedDistances;
            sortedDistances = allBoxDistances.OrderBy(d => d.distance).ToList();

            BoxDistance lastDistance = null;

            List<BoxDistance> uniqueDistances = new List<BoxDistance>();

            foreach (BoxDistance distance in sortedDistances)
            {
                if (lastDistance != null)
                {
                    if ((lastDistance.distance != distance.distance) ||
                            (!((lastDistance.id == distance.id && lastDistance.id2 == distance.id2) ||
                        (lastDistance.id == distance.id2 && lastDistance.id2 == distance.id))))
                    {
                        uniqueDistances.Add(distance);
                        Circuit circuit = new Circuit();
                        allCircuits.Add(circuit);
                        lastDistance = distance;
                    }
                }
                else
                {
                    uniqueDistances.Add(distance);
                    Circuit circuit = new Circuit();
                    allCircuits.Add(circuit);
                    lastDistance = distance;
                }
            }

            int numDistance = 0;

            foreach (BoxDistance distance in uniqueDistances)
            {
                if (numDistance < numConnections)
                {
                    foreach (Circuit circuit in allCircuits)
                    {
                        if (circuit.contains(distance.id))
                        {
                            circuit.addID(distance.id2);
                            break;
                        }
                        else if (circuit.contains(distance.id2))
                        {
                            circuit.addID(distance.id);
                            break;
                        }
                        else if (circuit.numIDs() == 0)
                        {
                            circuit.addID(distance.id2);
                            circuit.addID(distance.id);
                            break;
                        }
                    }
                    numDistance++;
                }
                else
                {
                    break;
                }
            }

            int index = 0;

            List<Circuit> circuitsToRemove = new List<Circuit>();

            foreach (Circuit circuit in allCircuits)
            {
                if (circuit.numIDs() == 0)
                {
                    circuitsToRemove.Add(circuit);
                }
            }

            foreach (Circuit circuit in circuitsToRemove)
            {
                allCircuits.Remove(circuit);
            }

            circuitsToRemove.Clear();

            foreach (Circuit circuit in allCircuits)
            {
                for (int currentIndex= 0; currentIndex< allCircuits.Count; currentIndex++)
                {
                    if (index != currentIndex)
                    {
                        Circuit otherCircuit = allCircuits[currentIndex];

                        List<int> ids = circuit.getIDs();
                        foreach (int id in ids)
                        {
                            if (otherCircuit.contains(id))
                            {
                                circuit.addID(otherCircuit.getIDs());
                                circuitsToRemove.Add(otherCircuit);
                                otherCircuit.clearIDs();
                                break;
                            }
                        }
                    }
                }

                index++;
            }

            foreach (Circuit circuit in circuitsToRemove)
            {
                allCircuits.Remove(circuit);
            }


            List<Circuit> orderedCircuits = allCircuits.OrderByDescending(r => r.numIDs()).ToList();

            Int64 circuitTotal = orderedCircuits[0].numIDs() * orderedCircuits[1].numIDs() * orderedCircuits[2].numIDs();
            
            lblResult.Text = "We added " + junctionBoxes.Count + " boxes. The circuit total is " + circuitTotal + ".";
        }

        protected Int64 connectCircuitsAndCalculateDistance(int junctionBoxStartIndex, List<Circuit> circuits)
        {
            Int64 distanceFromSocket = 0;


            while (circuits.Count > 0)
            {
                Int64 smallestDistance = -1;
                int smallestID1 = -1;
                int smallestID2 = -1;

                for (int currentIndex = junctionBoxStartIndex; currentIndex < junctionBoxes.Values.Count; currentIndex++)
                {
                    JunctionBox box = junctionBoxes[currentIndex];

                    foreach (BoxDistance distance in box.getDistances())
                    {
                        if (distance.distance < smallestDistance || smallestDistance == -1)
                        {
                            smallestDistance = distance.distance;
                            smallestID1 = distance.id;
                            smallestID2 = box.id;
                        }
                    }

                    Circuit circuit = new Circuit();
                    circuits.Add(circuit);

                    junctionBoxStartIndex++;
                }
            }           

            return distanceFromSocket;
        }

        private Int64 calculateDistance(Int64 x1, Int64 x2, Int64 y1, Int64 y2, Int64 z1, Int64 z2)
        {
            Int64 distance = 0;

            Int64 xDistance = x1 - x2;
            Int64 yDistance = y1 - y2;
            Int64 zDistance = z1 - z2;

            distance = (xDistance * xDistance) + (yDistance * yDistance) + (zDistance * zDistance);

            return distance;
        }

        // Use this to keep track of the ranges
        public class JunctionBox
        {
            public Int64 x { get; set; }
            public Int64 y { get; set; }
            public Int64 z { get; set; }
            public int id { get; set; }
            public List<BoxDistance> distances = new List<BoxDistance>();
            
            public JunctionBox(Int64 x, Int64 y, Int64 z, int numTotalBoxes, int id)
            {
                this.x = x;
                this.y = y;
                this.z = z;
                this.id = id;
            }

            public void addNewBoxDistance(BoxDistance distance)
            {
                distances.Add(distance);
            }

            public List<BoxDistance> getDistances()
            {
                return distances;
            }
        }

        public class BoxDistance
        {
            public int id { get; set;}
            public int id2 { get; set; }
            public Int64 distance { get; set; }
            public List<int> distanceIDs = new List<int>();

            public BoxDistance(int id, int id2, Int64 distance)
            {
                this.id = id;
                this.distance = distance;
                this.id2 = id2;

                distanceIDs.Add(id);
                distanceIDs.Add(id2);
            }

            public Boolean containsID(int id)
            {
                return distanceIDs.Contains(id);
            }
        }

        public class SingleCircuit
        {
            public int id1 { get; set; }
            public int id2 { get; set; }

            public SingleCircuit(int id1, int id2)
            {
                this.id1 = id1;
                this.id2 = id2;
            }
        }
        public class Circuit
        {
            public List<int> ids = new List<int>();

            public Circuit()
            {

            }

            public void addID(int id)
            {
                if (!contains(id))
                {
                    ids.Add(id);
                }
            }

            public void addID(List<int> idsToAdd)
            {
                foreach (int id in idsToAdd)
                {
                    if (!contains(id))
                    {
                        ids.Add(id);
                    }
                }
            }

            public Boolean contains(int id)
            {
                return ids.Contains(id);
            }

            public int numIDs()
            { 
                return ids.Count; 
            }

            public List<int> getIDs()
            {
                return ids;
            }

            public void clearIDs()
            {
                ids.Clear();
            }
        }
    }
}