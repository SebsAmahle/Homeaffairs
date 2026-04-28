using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FA5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Form constructor - runs when the form loads
        }

       
        // CLASS: CitizenProfile
        // PURPOSE: Stores citizen information and validates 
        public class CitizenProfile
        {
            // Stores citizen full name
            public string FullName { get; set; }

            // Stores South African ID number
            public string IDNumber { get; set; }

            // Stores calculated age
            public int Age { get; set; }

            // Stores citizenship status (e.g. Citizen, Permanent Resident)
            public string CitizenshipStatus { get; set; }

            // Constructor: initializes citizen object
            public CitizenProfile(string name, string id, string status)
            {
                FullName = name;
                IDNumber = id;
                CitizenshipStatus = status;

                // Automatically calculate age when object is created
                Age = CalculateAge();
            }

           
            // METHOD: CalculateAge
            // PURPOSE: Extracts birthdate from SA ID and calculates age
            
            private int CalculateAge()
            {
                try
                {
                    // Extract year, month, and day from ID number
                    string yy = IDNumber.Substring(0, 2);
                    string mm = IDNumber.Substring(2, 2);
                    string dd = IDNumber.Substring(4, 2);

                    // Convert string values to integers
                    int year = int.Parse(yy);
                    int month = int.Parse(mm);
                    int day = int.Parse(dd);

                    // Get current year last 2 digits
                    int currentYear2Digits = DateTime.Now.Year % 100;

                    // Determine correct century (1900 or 2000)
                    if (year <= currentYear2Digits)
                    {
                        year += 2000;
                    }
                    else
                    {
                        year += 1900;
                    }

                    // Create birthdate object
                    DateTime birthDate = new DateTime(year, month, day);

                    // Calculate age based on year difference
                    int age = DateTime.Now.Year - birthDate.Year;

                    // Adjust age if birthday hasn't occurred yet this year
                    if (DateTime.Now < birthDate.AddYears(age))
                    {
                        age--;
                    }

                    return age;
                }
                catch
                {
                    // Return 0 if ID format is invalid
                    return 0;
                }
            }

            
            // METHOD: ValidateID
            // PURPOSE: Checks if SA ID number is valid
            
            public string ValidateID()
            {
                // Check if ID has correct length (13 digits)
                if (IDNumber.Length != 13)
                {
                    return "Invalid ID: ID number must contain 13 digits.";
                }

                // Check if ID contains only numbers
                if (!long.TryParse(IDNumber, out _))
                {
                    return "Invalid ID: ID number must be numeric.";
                }

                // Check if calculated age is realistic
                if (Age <= 0 || Age > 120)
                {
                    return "Invalid ID: Birth date is incorrect.";
                }

                // If all checks pass
                return "ID Number is VALID";
            }
        }

        
        // EVENT: Name textbox input change
        // PURPOSE: Currently not used
        
        private void nametextbox_TextChanged(object sender, EventArgs e)
        {

        }

        
        // EVENT: ID textbox input change
        // PURPOSE: Currently not used
        
        private void IDtextBox_TextChanged(object sender, EventArgs e)
        {

        }

        
        // EVENT: Citizenship dropdown selection
        // PURPOSE: Currently not used
        
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
        // BUTTON: Validate ID
        // PURPOSE: Creates object and validates ID number
        
        private void Validatebutton1_Click(object sender, EventArgs e)
        {
            try
            {
                // Get user input and remove spaces
                string name = nametextbox.Text.Trim();
                string id = IDtextBox.Text.Trim();
                string status = comboBox1.Text;

                // Create citizen object
                CitizenProfile person = new CitizenProfile(name, id, status);

                // Validate ID using method
                string result = person.ValidateID();

                // Display validation result
                textBox3.Text = result;

                // Show validation timestamp
                label4.Text = "Validated on: " +
                              DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                // Show error message if something goes wrong
                MessageBox.Show(ex.Message);
            }
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        
        // BUTTON: Generate full profile
        // PURPOSE: Displays citizen details + validation result
       
        private void Generatebutton2_Click(object sender, EventArgs e)
        {
            try
            {
                // Get input values
                string name = nametextbox.Text.Trim();
                string id = IDtextBox.Text.Trim();
                string status = comboBox1.Text;

                // Create citizen object
                CitizenProfile person = new CitizenProfile(name, id, status);

                // Build formatted output string
                string output =
                    "----- CITIZEN PROFILE -----" + Environment.NewLine +
                    "Full Name: " + person.FullName + Environment.NewLine +
                    "ID Number: " + person.IDNumber + Environment.NewLine +
                    "Age: " + person.Age + Environment.NewLine +
                    "Citizenship Status: " + person.CitizenshipStatus + Environment.NewLine +
                    "Validation: " + person.ValidateID();

                // Allow multiline display
                textBox3.Multiline = true;

                // Display full profile output
                textBox3.Text = output;

                // Show generation timestamp
                label4.Text = "Generated On: " +
                              DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            }
            catch (Exception ex)
            {
                // Handle errors safely
                MessageBox.Show(ex.Message);
            }
        }

        
        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}