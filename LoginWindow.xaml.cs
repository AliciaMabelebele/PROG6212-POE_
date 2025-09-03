using System;
using System.Windows;
using System.Windows.Controls;

namespace CMCS
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        // This button click handler simulates login and opens the appropriate window.
        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string selectedRole = ((ComboBoxItem)cmbRole.SelectedItem).Content.ToString();

            switch (selectedRole)
            {
                case "Lecturer":
                    LecturerDashboard lecturerDashboard = new LecturerDashboard();
                    lecturerDashboard.Show();
                    break;
                case "Coordinator":
                case "Manager":
                    CoordinatorDashboard coordinatorDashboard = new CoordinatorDashboard();
                    coordinatorDashboard.Show();
                    break;
                default:
                    MessageBox.Show("Please select a role.");
                    break;
            }

            this.Close(); // Close the login window after making a selection
        }
    }
}