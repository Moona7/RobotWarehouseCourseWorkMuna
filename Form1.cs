using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Windows.Forms;
using System.Xml;

namespace SoftwareDevCourseWorkMuna
{
    // Main form class
    public partial class Form1 : Form
    {
        // Lists to store job, robot, and charging point data
        private List<Jobs> jobList = new List<Jobs>();
        private List<Robot> robotList = new List<Robot>();
        private List<ChargingPoint> chargingpointlist = new List<ChargingPoint>();

        // Constructor
        public Form1()
        {
            InitializeComponent();

            // Create 5 robots with specified names and start positions
            robotList.Add(new Robot { RobotName = "Evan", StartPosX = 0, StartPosY = 0 });
            robotList.Add(new Robot { RobotName = "Makason", StartPosX = 0, StartPosY = 100 });
            robotList.Add(new Robot { RobotName = "Muna", StartPosX = 100, StartPosY = 100 });
            robotList.Add(new Robot { RobotName = "Alena", StartPosX = 50, StartPosY = 50 });
            robotList.Add(new Robot { RobotName = "Julian", StartPosX = 0, StartPosY = 50 });

            // Create 4 charging points with specified names and positions
            chargingpointlist.Add(new ChargingPoint { ChargingPointName = "CP1", PosX = 0, PosY = 0 });
            chargingpointlist.Add(new ChargingPoint { ChargingPointName = "CP2", PosX = 0, PosY = 100 });
            chargingpointlist.Add(new ChargingPoint { ChargingPointName = "CP3", PosX = 100, PosY = 0 });
            chargingpointlist.Add(new ChargingPoint { ChargingPointName = "CP4", PosX = 100, PosY = 100 });
        }

        // Button store code to job data in XML format
        private void btnStoreXml_Click_1(object sender, EventArgs e)
        {
            try
            {
                int weight; // Variable to store weight

                // Get the values from the text boxes
                string startPos = txtStartpos.Text;
                string endPos = txtEndPos.Text;
                string weightStr = txtWeight.Text;

                // Makes sure the weight input is between 0 to 25
                if (!int.TryParse(weightStr, out weight) || weight < 0 || weight > 25)
                {
                    throw new ArgumentException("Invalid input! Please enter a valid numeric value for weight between 0 and 25kg.");
                }

                // Ensure weight is input
                if (string.IsNullOrWhiteSpace(weightStr))
                {
                    throw new ArgumentException("Please enter the weight.");
                }

                // Split the start and end positions
                string[] startPosValues = startPos.Split(',');
                string[] endPosValues = endPos.Split(',');

                // Validate the number of values in the input
                if (startPosValues.Length != 2 || endPosValues.Length != 2)
                {
                    throw new ArgumentException("Invalid input format! Please enter positions in the format 'x,y'.");
                }

                // Parse the x and y values
                int xStart = int.Parse(startPosValues[0]);
                int yStart = int.Parse(startPosValues[1]);
                int xEnd = int.Parse(endPosValues[0]);
                int yEnd = int.Parse(endPosValues[1]);

                // Makes sure the values of x and y input are between 0 to 100
                if (xStart < 0 || xStart > 100 || yStart < 0 || yStart > 100 ||
                    xEnd < 0 || xEnd > 100 || yEnd < 0 || yEnd > 100)
                {
                    throw new ArgumentException("Invalid input! Positions must be between 0 and 100.");
                }

                // Create a new job object
                Jobs newJob = new Jobs
                {
                    StartPos = startPos,
                    EndPos = endPos,
                    Weight = weight.ToString(),
                    Complete = 0 // Set the job as incomplete by default
                };

                // Add the job to the list
                jobList.Add(newJob);

                // Create XML document and save data
                XmlDocument jobXml = new XmlDocument();
                XmlElement jobElement = jobXml.CreateElement("job");
                jobElement.SetAttribute("JobID", newJob.JobID.ToString());
                jobElement.SetAttribute("StartPos", newJob.StartPos);
                jobElement.SetAttribute("EndPos", newJob.EndPos);
                jobElement.SetAttribute("Weight", newJob.Weight);
                jobElement.SetAttribute("Complete", newJob.Complete.ToString()); // Store complete/incomplete value
                jobXml.AppendChild(jobElement);

                // Saves the job XML file with error handling for when something goes wrong
                try
                {
                    jobXml.Save("job.xml");
                    MessageBox.Show("Data saved to XML successfully!");
                }
                catch (XmlException)
                {
                    MessageBox.Show("Error occurred while saving data to XML: Unable to save XML file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                // Insert the XML data into the Jobs table in the database
                string insertQuery = $"INSERT INTO Jobs (StartPos, EndPos, Weight, Complete) " +
                    $"SELECT " +
                    $"'{newJob.StartPos}', " +
                    $"'{newJob.EndPos}', " +
                    $"{newJob.Weight}, " +
                    $"{newJob.Complete}";

                // Execute the SQL query to insert data into the Jobs table
                string response = DBAccess.sqlChange(insertQuery);
                MessageBox.Show("Successfully saved your data into database"); // Display the response from the database operation

                // Clear text boxes after successful data insertion
                txtStartpos.Text = "";
                txtEndPos.Text = "";
                txtWeight.Text = "";
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred while saving data: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Button ShowIncompJobs code for displaying incomplete jobs
        private void ShowIncompJobsBtn_Click(object sender, EventArgs e)
        {
            string result = "";

            try
            {
                string connectionString = "Data Source=Robots.db;"; // Replace with your connection string
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Query to retrieve incomplete jobs (where jobs= 0) from the Jobs table
                    string query = "SELECT * FROM Jobs WHERE Complete = 0";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int jobID = Convert.ToInt32(reader["JobID"]);
                                string startPos = reader["StartPos"].ToString();
                                string endPos = reader["EndPos"].ToString();
                                double weight = Convert.ToDouble(reader["Weight"]);

                                int xStart = int.Parse(startPos.Split(',')[0]);
                                int yStart = int.Parse(startPos.Split(',')[1]);
                                int xEnd = int.Parse(endPos.Split(',')[0]);
                                int yEnd = int.Parse(endPos.Split(',')[1]);

                                double distance = CalculateDistance(xStart, yStart, xEnd, yEnd);

                                result += "Job ID: " + jobID + "\r\n";
                                result += "Start Position: (" + xStart + ", " + yStart + ")\r\n";
                                result += "End Position: (" + xEnd + ", " + yEnd + ")\r\n";
                                result += "Distance between jobs: " + distance.ToString("0.00") + " metres\r\n";
                                result += "Weight to be carried: " + weight + " kg\r\n";
                                result += "\r\n";
                            }
                        }
                    }
                }
            }
            catch (Exception ex) // exception handling
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            txtResult.Text = result;
        }

        // Button code for executing database queries
        private void btnQuery_Click(object sender, EventArgs e)
        {
            string temp = textBox2.Text;
            string response = DBAccess.sqlQuery(temp);

            txtResult.Text = response;
        }


        // Button code for assigning a random robot to job and saving data to robot history and status table
        private void startJobBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the selected job ID from the textbox
                int selectedJobID = int.Parse(txtJobID.Text);

                // Check if the selected job exists and is incomplete in the database
                string connectionString = "Data Source=Robots.db;";
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    // Query to check if the job exists and is incomplete
                    string query = $"SELECT * FROM Jobs WHERE JobID = {selectedJobID} AND Complete = 0";
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Job exists and is incomplete
                            {
                                // Select a random robot
                                Random random = new Random();
                                int randomIndex = random.Next(0, robotList.Count);
                                Robot assignedRobot = robotList[randomIndex];

                                // Assign the robot's name to the job
                                string robotName = assignedRobot.RobotName;

                                // Get the current battery level of the assigned robot from the RobotStatus table
                                decimal currentBatteryLevel = GetRobotBatteryLevel(connection, robotName);

                                // Check if the battery level is below or equal to 36%
                                if (currentBatteryLevel <= 36)
                                {
                                    // Find the nearest charging point
                                    ChargingPoint nearestChargingPoint = FindNearestChargingPoint(assignedRobot);

                                    // Calculate distance to the charging point
                                    double distanceToChargingPoint = CalculateDistance(assignedRobot.StartPosX, assignedRobot.StartPosY, nearestChargingPoint.PosX, nearestChargingPoint.PosY);

                                    // Calculate time taken to reach the charging point
                                    double timeToChargingPoint = distanceToChargingPoint / 5; // Speed of 5 m/s

                                    // Update robot's current position to the charging point's position
                                    assignedRobot.StartPosX = nearestChargingPoint.PosX;
                                    assignedRobot.StartPosY = nearestChargingPoint.PosY;

                                    // Update the battery life to 100% because it reached the charging point
                                    currentBatteryLevel = 100;

                                    // Calculate time taken for charging (3 minutes)
                                    double chargingTime = 180; // 3 minutes in seconds

                                    // Calculate distance from charging point to job's start position
                                    int xStart = int.Parse(reader["StartPos"].ToString().Split(',')[0]);
                                    int yStart = int.Parse(reader["StartPos"].ToString().Split(',')[1]);
                                    // Calculate distance from charging point to job's start position
                                    double distanceToStartFromChargingPoint = CalculateDistance(nearestChargingPoint.PosX, nearestChargingPoint.PosY, xStart, yStart);

                                    // Calculate time taken to travel from charging point to start position
                                    double timeFromChargingPointToStart = distanceToStartFromChargingPoint / 5; // Speed of 5 m/s

                                    // Calculate distance from start position to end position
                                    int xEnd = int.Parse(reader["EndPos"].ToString().Split(',')[0]);
                                    int yEnd = int.Parse(reader["EndPos"].ToString().Split(',')[1]);
                                    double distanceFromStartToEnd = CalculateDistance(xStart, yStart, xEnd, yEnd);

                                    // Calculate time taken to travel from start position to end position
                                    double timeFromStartToEnd = distanceFromStartToEnd / 5; // Speed of 5 m/s

                                    // Update job details to reflect charging
                                    txtResult.Text = $"Robot {robotName} has charged at the nearest charging point.\r\n" +
                                                     $"Charging time: 3 minutes.\r\n";

                                    // Calculate total distance
                                    double totalDistance = distanceToChargingPoint + distanceToStartFromChargingPoint + distanceFromStartToEnd;

                                    // Calculate total distance after charge
                                    double totalDistanceAfterCharge = distanceToStartFromChargingPoint + distanceFromStartToEnd;

                                    // Calculate total time
                                    double totalTime = timeToChargingPoint + chargingTime + timeFromChargingPointToStart + timeFromStartToEnd;

                                    // Get weight
                                    double weight = double.Parse(reader["Weight"].ToString());

                                    // Determine battery drain rate based on weight
                                    decimal batteryDrainRate = DetermineBatteryDrainRate(weight);

                                    // Calculate battery drain during the job
                                    decimal batteryDrainDuringJob = (decimal)totalDistanceAfterCharge * batteryDrainRate;

                                    // Calculate battery life after the job
                                    decimal batteryLifeAfterJob = currentBatteryLevel - batteryDrainDuringJob;
                                    if (batteryLifeAfterJob > 100) // Ensure battery life does not exceed 100%
                                    {
                                        batteryLifeAfterJob = 100;
                                    }

                                    // Update the battery life of the assigned robot after the job
                                    currentBatteryLevel = batteryLifeAfterJob;

                                    // Update the battery level in the RobotStatus table
                                    UpdateRobotBatteryLevel(connection, robotName, currentBatteryLevel);

                                    // Update RobotHistory table
                                    string insertHistoryQuery = $"INSERT INTO RobotHistory (RobotName, StartTime, EndTime, BattLevel, Charge) " +
                                        $"VALUES ('{robotName}', '00 s', '{totalTime.ToString("0.##")} s', '{currentBatteryLevel.ToString("0.##")} %', 1)";
                                    using (SQLiteCommand insertHistoryCommand = new SQLiteCommand(insertHistoryQuery, connection))
                                    {
                                        insertHistoryCommand.ExecuteNonQuery();
                                    }

                                    // Check if the robot status exists in the RobotStatus table
                                    query = $"SELECT COUNT(*) FROM RobotStatus WHERE RobotName = '{robotName}'";
                                    using (SQLiteCommand checkCommand = new SQLiteCommand(query, connection))
                                    {
                                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                                        if (count > 0) // Robot status exists, update existing record
                                        {
                                            // Update RobotStatus table
                                            string updateStatusQuery = $"UPDATE RobotStatus SET CBattLevel = '{currentBatteryLevel.ToString("0.##")} %', " +
                                                $"TotalDist = TotalDist + '{totalDistance.ToString("0.##")} m', " +
                                                $"NoOfJobs = NoOfJobs + 1, " +
                                                $"Location = '{xEnd},{yEnd}'" +
                                                $"WHERE RobotName = '{robotName}'";
                                            using (SQLiteCommand updateStatusCommand = new SQLiteCommand(updateStatusQuery, connection))
                                            {
                                                updateStatusCommand.ExecuteNonQuery();
                                            }
                                        }
                                        else // Robot status does not exist, insert new record
                                        {
                                            // Insert new record into RobotStatus table
                                            string insertStatusQuery = $"INSERT INTO RobotStatus (RobotName, CBattLevel, TotalDist, NoOfJobs, Location) " +
                                                $"VALUES ('{robotName}', '{currentBatteryLevel.ToString("0.##")} %', '{totalDistance.ToString("0.##")} m', 1, '{xEnd},{yEnd}')";
                                            using (SQLiteCommand insertStatusCommand = new SQLiteCommand(insertStatusQuery, connection))
                                            {
                                                insertStatusCommand.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                    // Update the job's status to indicate that it has been assigned in the database
                                    string updateQuery = $"UPDATE Jobs SET Complete = 1 WHERE JobID = {selectedJobID}";
                                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                                    {
                                        updateCommand.ExecuteNonQuery();
                                    }

                                    // Display job details including robot, distances, weight, battery, and time taken
                                    string jobDetails = $"Job {selectedJobID} has been assigned to {assignedRobot.RobotName}.\r\n" +
                                                        $"Distance from current position to nearest charging point: {distanceToChargingPoint.ToString("0.00")} meters.\r\n" +
                                                        $"Charging time: {chargingTime} seconds.\r\n" +
                                                        $"Distance from nearest charging point to job's start position: {distanceToStartFromChargingPoint.ToString("0.00")} meters.\r\n" +
                                                        $"Distance from start position to end position: {distanceFromStartToEnd.ToString("0.00")} meters.\r\n" +
                                                        $"Total distance traveled: {totalDistance.ToString("0.00")} meters.\r\n" +
                                                        $"Weight carried by the robot: {reader["Weight"]} kg.\r\n" +
                                                        $"Battery level after the job: {currentBatteryLevel.ToString("0.00")}%.\r\n" +
                                                        $"Time taken to complete the job: {totalTime.ToString("0.00")} seconds.";

                                    // Display the job details in the result textbox
                                    txtResult.Text = jobDetails;
                                }
                                else
                                {
                                    // Proceed with the job without charging
                                    int xStart = int.Parse(reader["StartPos"].ToString().Split(',')[0]);
                                    int yStart = int.Parse(reader["StartPos"].ToString().Split(',')[1]);
                                    int xEnd = int.Parse(reader["EndPos"].ToString().Split(',')[0]);
                                    int yEnd = int.Parse(reader["EndPos"].ToString().Split(',')[1]);

                                    double distanceToStart = CalculateDistance(assignedRobot.StartPosX, assignedRobot.StartPosY, xStart, yStart);
                                    double distanceToEnd = CalculateDistance(xStart, yStart, xEnd, yEnd);
                                    double totalDistance = distanceToStart + distanceToEnd;

                                    // Calculate time taken (in seconds) based on the constant speed of 5m/s
                                    double timeTaken = totalDistance / 5; // Speed of 5 m/s

                                    // Get the current battery level of the assigned robot from the RobotStatus table
                                    currentBatteryLevel = GetRobotBatteryLevel(connection, robotName);

                                    // Calculate battery drain rate based on weight
                                    double weight = double.Parse(reader["Weight"].ToString());
                                    decimal batteryDrainRate = DetermineBatteryDrainRate(weight);

                                    // Update the battery life of the assigned robot
                                    currentBatteryLevel -= (decimal)totalDistance * batteryDrainRate;

                                    // Update the battery level in the RobotStatus table
                                    UpdateRobotBatteryLevel(connection, robotName, currentBatteryLevel);

                                    // Update RobotHistory table
                                    string insertHistoryQuery = $"INSERT INTO RobotHistory (RobotName, StartTime, EndTime, BattLevel, Charge) " +
                                        $"VALUES ('{robotName}', '00 s', '{timeTaken.ToString("0.##")} s', '{currentBatteryLevel.ToString("0.##")} %', 0)";
                                    using (SQLiteCommand insertHistoryCommand = new SQLiteCommand(insertHistoryQuery, connection))
                                    {
                                        insertHistoryCommand.ExecuteNonQuery();
                                    }

                                    // Check if the robot status exists in the RobotStatus table
                                    query = $"SELECT COUNT(*) FROM RobotStatus WHERE RobotName = '{robotName}'";
                                    using (SQLiteCommand checkCommand = new SQLiteCommand(query, connection))
                                    {
                                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());
                                        if (count > 0) // Robot status exists, update existing record
                                        {
                                            // Update RobotStatus table
                                            string updateStatusQuery = $"UPDATE RobotStatus SET CBattLevel = '{currentBatteryLevel.ToString("0.##")} %', " +
                                                $"TotalDist = TotalDist + '{totalDistance.ToString("0.##")} m', " +
                                                $"NoOfJobs = NoOfJobs + 1, " +
                                                $"Location = '{xEnd},{yEnd}'" +
                                                $"WHERE RobotName = '{robotName}'";
                                            using (SQLiteCommand updateStatusCommand = new SQLiteCommand(updateStatusQuery, connection))
                                            {
                                                updateStatusCommand.ExecuteNonQuery();
                                            }
                                        }
                                        else // Robot status does not exist, insert new record
                                        {
                                            // Insert new record into RobotStatus table
                                            string insertStatusQuery = $"INSERT INTO RobotStatus (RobotName, CBattLevel, TotalDist, NoOfJobs, Location) " +
                                                $"VALUES ('{robotName}', '{currentBatteryLevel.ToString("0.##")} %', '{totalDistance.ToString("0.##")} m', 1, '{xEnd},{yEnd}')";
                                            using (SQLiteCommand insertStatusCommand = new SQLiteCommand(insertStatusQuery, connection))
                                            {
                                                insertStatusCommand.ExecuteNonQuery();
                                            }
                                        }
                                    }
                                    // Update the job's status to indicate that it has been assigned in the database
                                    string updateQuery = $"UPDATE Jobs SET Complete = 1 WHERE JobID = {selectedJobID}";
                                    using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                                    {
                                        updateCommand.ExecuteNonQuery();
                                    }

                                    // Display job details including robot, distances, weight, battery, and time taken
                                    string jobDetails = $"Job {selectedJobID} has been assigned to {assignedRobot.RobotName}.\r\n" +
                                                        $"Distance from current position to start position: {distanceToStart.ToString("0.00")} meters.\r\n" +
                                                        $"Distance from start position to end position: {distanceToEnd.ToString("0.00")} meters.\r\n" +
                                                        $"Total distance traveled: {totalDistance.ToString("0.00")} meters.\r\n" +
                                                        $"Weight carried by the robot: {reader["Weight"]} kg.\r\n" +
                                                        $"Battery level after the job: {currentBatteryLevel.ToString("0.00")}%.\r\n" +
                                                        $"Time taken to complete the job: {timeTaken.ToString("0.00")} seconds.";

                                    // Display the job details in the result textbox
                                    txtResult.Text = jobDetails;
                                }
                            }
                            else // Job does not exist or is already complete
                            {
                                MessageBox.Show("The job you selected does not exist or has already been completed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (FormatException)// exception handling
            {
                MessageBox.Show("Please enter a valid job ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        // Status button code for displaying robot status
        private void robotStatusBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                string result = "";

                // Connect to the database
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=Robots.db;"))
                {
                    connection.Open();

                    // Query to get robot status information
                    string query = @"SELECT RobotName, CBattLevel, TotalDist, NoOfJobs, Location
                             FROM RobotStatus";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Read robot status data from the database
                                string robotName = reader["RobotName"].ToString();
                                double batteryLevel = Convert.ToDouble(reader["CBattLevel"]);
                                double totalDistance = Convert.ToDouble(reader["TotalDist"]);
                                int jobsAssigned = Convert.ToInt32(reader["NoOfJobs"]);
                                string location = reader["Location"].ToString();
                                string[] locationParts = location.Split(',');

                                if (locationParts.Length == 2 && int.TryParse(locationParts[0], out int xPos) && int.TryParse(locationParts[1], out int yPos))
                                {
                                    // if the location parts string is in the right format, print out the result 

                                    result += "Robot Name: " + robotName + Environment.NewLine;
                                    result += "Battery Level: " + batteryLevel.ToString("0.##") + "%" + Environment.NewLine;
                                    result += "Total Distance Traveled: " + totalDistance.ToString("0.00") + " meters" + Environment.NewLine;
                                    result += "Jobs Assigned: " + jobsAssigned + Environment.NewLine;
                                    result += "Location: (" + xPos + ", " + yPos + ")" + Environment.NewLine;
                                    result += Environment.NewLine; // Add a blank line between robot status
                                }
                            }
                        }
                    }
                }

                // Display the result in the txtResult textbox
                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        // Button code to calculate distance between two robots
        private void calcDistBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Gets robot names
                string robotAName = txtRobA.Text.Trim(); 
                string robotBName = txtRobB.Text.Trim(); 

                // Query the RobotStatus table to get the locations of the specified robots
                string queryRobotA = $"SELECT Location FROM RobotStatus WHERE RobotName = '{robotAName}'";
                string queryRobotB = $"SELECT Location FROM RobotStatus WHERE RobotName = '{robotBName}'";

                // Gets Robot locations
                string locationA = DBAccess.sqlQuery(queryRobotA);
                string locationB = DBAccess.sqlQuery(queryRobotB);

                // Parse the locations to extract the X and Y coordinates
                string[] partsA = locationA.Trim('(', ')').Split(',');
                string[] partsB = locationB.Trim('(', ')').Split(',');

                int xA = int.Parse(partsA[0].Trim());
                int yA = int.Parse(partsA[1].Trim());
                int xB = int.Parse(partsB[0].Trim());
                int yB = int.Parse(partsB[1].Trim());

                // Calculate the distance between the two robots' current locations
                double distance = CalculateDistance(xA, yA, xB, yB);

                // Display the distance between the robots in the txtResult textbox
                txtResult.Text = $"The distance between {robotAName} and {robotBName} is: {distance.ToString("0.00")} meters";
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while calculating the distance: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }



        // Button code to find the nearest robot to a location input
        private void nearestRobotBtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Parse the input coordinates entered by the user
                string[] inputCoords = txtNearestLoc.Text.Trim().Split(',');
                if (inputCoords.Length != 2)
                {
                    MessageBox.Show("Invalid input format! Please enter coordinates in the format 'x,y'.");
                    return;
                }

                if (!int.TryParse(inputCoords[0], out int xInput) || !int.TryParse(inputCoords[1], out int yInput))
                {
                    MessageBox.Show("Invalid input! Please enter valid numeric values for coordinates.");
                    return;
                }

                double minDistance = double.MaxValue;
                string nearestRobotName = null;
                string nearestLocation = null;

                // Query the RobotStatus table to get the locations of all robots
                string query = "SELECT RobotName, Location FROM RobotStatus";
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=Robots.db;"))
                {
                    connection.Open();
                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string robotName = reader["RobotName"].ToString();
                                string location = reader["Location"].ToString();

                                // Parse the location to extract the X and Y coordinates
                                string[] parts = location.Trim('(', ')').Split(',');
                                int xRobot = int.Parse(parts[0].Trim());
                                int yRobot = int.Parse(parts[1].Trim());

                                // Calculate the distance between the input coordinates and the robot's location
                                double distance = CalculateDistance(xInput, yInput, xRobot, yRobot);
                                if (distance < minDistance)
                                {
                                    minDistance = distance;
                                    nearestRobotName = robotName;
                                    nearestLocation = location;
                                }
                            }
                        }
                    }
                }

                // Display the name and location of the nearest robot in the txtResult textbox
                if (nearestRobotName != null)
                {
                    txtResult.Text = $"Nearest robot: {nearestRobotName}, Location: {nearestLocation}";
                }
                else
                {
                    txtResult.Text = "No robots found.";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Button code to find the robot that has traveled the furthest
        private void FurthestRob_Click(object sender, EventArgs e)
        {
            try
            {
                string result = "";

                // Connect to the database
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=Robots.db;"))
                {
                    connection.Open();

                    // Query to get the robot that has traveled the furthest
                    string query = @"SELECT RobotName, TotalDist FROM RobotStatus ORDER BY TotalDist DESC";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Check if there is at least one row returned
                            {
                                // Read robot status data from the database
                                string robotName = reader["RobotName"].ToString();
                                double totalDistance = Convert.ToDouble(reader["TotalDist"]);

                                // Construct the result string
                                result += "Furthest traveled robot is " + robotName + Environment.NewLine;
                                result += "Total Distance Traveled is: " + totalDistance.ToString("0.00") + " meters" + Environment.NewLine;
                            }
                            else
                            {
                                result = "No robot data found.";
                            }
                        }
                    }
                }

                // Display the result in the txtResult textbox
                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Button code to find the robot with the most assigned jobs
        private void MostAssignedRob_Click(object sender, EventArgs e)
        {
            try
            {
                string result = "";

                // Connect to the database
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=Robots.db;"))
                {
                    connection.Open();

                    // Query to get the robot that has traveled the furthest
                    string query = @"SELECT RobotName, NoOfJobs FROM RobotStatus ORDER BY NoOfJobs DESC";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read()) // Check if there is at least one row returned
                            {
                                // Read robot status data from the database
                                string robotName = reader["RobotName"].ToString();
                                double NoOfJobs = Convert.ToDouble(reader["NoOfJobs"]);

                                // Construct the result string
                                result += "The most jobs were assigned to " + robotName + Environment.NewLine;
                                result += "Total number of jobs assigned: " + NoOfJobs + Environment.NewLine;
                            }
                            else
                            {
                                result = "No robot data found.";
                            }
                        }
                    }
                }

                // Display the result in the txtResult textbox
                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Button code to display all the robot goal positions
        private void RobGoalPos_Click(object sender, EventArgs e)
        {

            try
            {
                string result = "";

                // Connect to the database
                using (SQLiteConnection connection = new SQLiteConnection("Data Source=Robots.db;"))
                {
                    connection.Open();

                    // Query to get robot status information including goal positions
                    string query = @"SELECT RobotName, Location 
                             FROM RobotStatus";

                    using (SQLiteCommand command = new SQLiteCommand(query, connection))
                    {
                        using (SQLiteDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                // Read robot status data from the database
                                string robotName = reader["RobotName"].ToString();
                                string location = reader["Location"].ToString();

                                // Construct the result string
                                result += $"The goal position for {robotName} is {location}" + Environment.NewLine;
                            }
                        }
                    }
                }

                // Display the result in the txtResult textbox
                txtResult.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Method to calculate the distance between two points
        private double CalculateDistance(int xStart, int yStart, int xEnd, int yEnd)
        {
            int diffX = xEnd - xStart;
            int diffY = yEnd - yStart;
            return Math.Sqrt(diffX * diffX + diffY * diffY);
        }

        // Method to retrieve the current battery level of a robot from the RobotStatus table
        private decimal GetRobotBatteryLevel(SQLiteConnection connection, string robotName)
        {
            string query = $"SELECT CBattLevel FROM RobotStatus WHERE RobotName = '{robotName}'";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                object result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string batteryLevelString = result.ToString().TrimEnd('%');
                    if (decimal.TryParse(batteryLevelString, out decimal batteryLevel))
                    {
                        return batteryLevel;
                    }
                    else
                    {
                        throw new Exception($"Invalid battery level format for robot '{robotName}'.");
                    }
                }
                else
                {
                    // If no battery level record is found, assume the battery level is 100%
                    return 100;
                }
            }
        }

        // Method to update the battery level of a robot in the RobotStatus table
        private void UpdateRobotBatteryLevel(SQLiteConnection connection, string robotName, decimal batteryLevel)
        {
            string updateQuery = $"UPDATE RobotStatus SET CBattLevel = '{batteryLevel.ToString("0.##")} %' WHERE RobotName = '{robotName}'";
            using (SQLiteCommand command = new SQLiteCommand(updateQuery, connection))
            {
                command.ExecuteNonQuery();
            }
        }


        // Method to determine the battery drain rate based on weight
        private decimal DetermineBatteryDrainRate(double weight)
        {
            decimal batteryDrainRate = 0.0m; // Default drain rate (0.0% per metre)

            if (weight > 0 && weight <= 5)
            {
                batteryDrainRate = 0; // No drain for weight <= 5kg
            }
            else if (weight > 5 && weight <= 10)
            {
                batteryDrainRate = 0.1053m; // Adjusted drain rate for weight > 5kg and <= 10kg
            }
            else if (weight > 10 && weight <= 15)
            {
                batteryDrainRate = 0.1111m; // Adjusted drain rate for weight > 10kg and <= 15kg
            }
            else if (weight > 15 && weight <= 20)
            {
                batteryDrainRate = 0.1176m; // Adjusted drain rate for weight > 15kg and <= 20kg
            }
            else if (weight > 20 && weight <= 25)
            {
                batteryDrainRate = 0.125m; // Adjusted drain rate for weight > 20kg and <= 25kg
            }

            return batteryDrainRate;
        }

        // Method to find the nearest charging point to the robot's current position
        private ChargingPoint FindNearestChargingPoint(Robot robot)
        {
            double minDistance = double.MaxValue;
            ChargingPoint nearestPoint = null;

            foreach (ChargingPoint point in chargingpointlist)
            {
                double distance = CalculateDistance(robot.StartPosX, robot.StartPosY, point.PosX, point.PosY);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    nearestPoint = point;
                }
            }

            return nearestPoint;
        }

        // Definition of the Jobs class
        public class Jobs
        {
            private string _startPos, _endPos;

            public int JobID { get; set; }
            public int Complete { get; set; }
            public string Weight { get; set; }
            public string RobotName { get; set; }
            public string StartPos
            {
                get => _startPos;
                set
                {
                    // Validate the input format (x,y)
                    string[] values = value.Split(',');
                    if (values.Length == 2 && int.TryParse(values[0], out _) && int.TryParse(values[1], out _))
                    {
                        _startPos = value;
                    }
                    else
                    {
                        throw new ArgumentException("Invalid input format! Please enter positions in the format 'x,y'.");
                    }
                }
            }
            public string EndPos
            {
                get => _endPos;
                set
                {
                    // Validate the input format (x,y)
                    string[] values = value.Split(',');
                    if (values.Length == 2 && int.TryParse(values[0], out _) && int.TryParse(values[1], out _))
                    {
                        _endPos = value;
                    }
                    else
                    {
                        throw new ArgumentException("Invalid input format! Please enter positions in the format 'x,y'.");
                    }
                }
            }
        }

        // Definition of the Robot class
        public class Robot
        {
            public string RobotName { get; set; }
            public int StartPosX { get; set; }
            public int StartPosY { get; set; }
            public decimal Battery { get; set; } 
            public int JobsAssigned { get; set; } // Counter for jobs assigned
            public double TotalTravelTime { get; set; } // Accumulator for total travel time
            public double TotalDistanceTraveled { get; set; } // New field to store total distance traveled by the robot


            public Robot()
            {
                Battery = 100; // Initialize battery level to 100 percent
                JobsAssigned = 0; // Initialize jobs assigned to 0
                TotalTravelTime = 0; // Initialize total travel time to 0
                TotalDistanceTraveled = 0; // Initialize total distance to 0
            }
        }

        // Definition of the ChargingPoint class
        public class ChargingPoint
        {
            public string ChargingPointName { get; set; }
            public int PosX { get; set; }
            public int PosY { get; set; }
        }
    }
}