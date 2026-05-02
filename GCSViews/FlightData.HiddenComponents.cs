using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
//km code
namespace MissionPlanner.GCSViews
{
    public partial class FlightData
    {
        /// <summary>
        /// List of hidden components that exist in memory but are not visible or interactive.
        /// </summary>
        private List<System.Windows.Forms.Control> hiddenComponents = new List<System.Windows.Forms.Control>();

        /// <summary>
        /// Initializes hidden components and makes them invisible and non-interactive.
        /// Call this from the constructor or during form initialization.
        /// </summary>
        private void InitializeHiddenComponents()
        {
            // Add your components to this list
            hiddenComponents = new List<System.Windows.Forms.Control>()
            {
                
                // Add more components as needed
            };

            // Hide all components in the list
            HideAllComponents();

            // Remove specific tabs
            RemoveTabsFromTabControl(new string[] { "tabQuick", "tabActions", "tabPagemessages", "tabActionsSimple", 
                "tabPagePreFlight", "tabTransponder", "tabServo", "tabAuxFunction", "tabScripts", "tabPayload", "tabDroneID" });
        }

        /// <summary>
        /// Hides all components in the hidden list.
        /// </summary>
        private void HideAllComponents()
        {
            foreach (var control in hiddenComponents)
            {
                control.Visible = false;
                control.Enabled = false;
            }
        }

        /// <summary>
        /// Shows a specific component by name.
        /// </summary>
        public void ShowComponent(string controlName)
        {
            var control = hiddenComponents.FirstOrDefault(c => c.Name == controlName);
            if (control != null)
            {
                control.Visible = true;
                control.Enabled = true;
            }
        }

        /// <summary>
        /// Hides a specific component by name.
        /// </summary>
        public void HideComponent(string controlName)
        {
            var control = hiddenComponents.FirstOrDefault(c => c.Name == controlName);
            if (control != null)
            {
                control.Visible = false;
                control.Enabled = false;
            }
        }

        /// <summary>
        /// Shows all hidden components.
        /// </summary>
        public void ShowAllComponents()
        {
            foreach (var control in hiddenComponents)
            {
                control.Visible = true;
                control.Enabled = true;
            }
        }

        /// <summary>
        /// Removes specified tabs from the tabControlactions TabControl.
        /// </summary>
        /// <param name="tabNamesToRemove">Array of tab names to remove (e.g., "tabTransponder", "tabServo")</param>
        public async void RemoveTabsFromTabControl(string[] tabNamesToRemove)
        {
            if (tabNamesToRemove == null || tabNamesToRemove.Length == 0)
                return;

            foreach (var tabName in tabNamesToRemove)
            {
                // If this is tabDroneID, wait a bit for the plugin to finish loading
                if (tabName == "tabDroneID")
                {
                    await System.Threading.Tasks.Task.Delay(500); // Non-blocking wait
                }

                // Find the tab by name
                TabPage tabToRemove = null;
                foreach (TabPage tab in tabControlactions.TabPages)
                {
                    if (tab.Name == tabName)
                    {
                        tabToRemove = tab;
                        break;
                    }
                }

                // Remove the tab if found
                if (tabToRemove != null)
                {
                    tabControlactions.TabPages.Remove(tabToRemove);
                    log.Debug("Removed tab: " + tabName);
                }
                else
                {
                    log.Debug("Tab not found: " + tabName);
                }
            }
        }
    }
}

// km end