namespace DepreciationForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Form Load event - initializes the form with default values
        /// </summary>
        private void Form1_Load(object sender, EventArgs e)
        {
            // Set up instructions text
            txbInstructions.Text = @"Welcome to the Depreciation Calculator!

This application helps you track and calculate asset depreciation using two methods:
1. Straight-Line Depreciation
2. Double-Declining Balance Depreciation

HOW TO USE:

1. Go to the 'Inventory' tab to add assets

2. Fill in the asset details:
   - Item Title: Name or description of the asset
   - Start Value: Initial purchase price or value
   - End/Salvage Value: Expected value at end of useful life
   - Life (in years): Expected useful life of the asset
   - Date Into Inventory: When you acquired the asset
   - Date Out of Inventory: Expected disposal date or end of useful life
   - Depreciation Type: Choose between Straight-Line or Double-Declining Balance

3. Click 'Add Item' to add the asset to your inventory list

4. Double-click any item in the list to load its details for editing

5. Select an item and click 'Remove Selected Item' to delete it from inventory

6. Go to the 'Summary' tab and click 'Calculate Inventory Total' to see:
   - Details of each asset
   - Current value of each asset
   - Total current value of all assets

DEPRECIATION METHODS:

Straight-Line: Depreciates by the same amount each year
   Formula: (Start Value - End Value) / Life Years

Double-Declining Balance: Depreciates faster in early years
   Formula: 2 × Straight-Line Rate × Book Value

Note: All calculations are based on the current date and will update automatically.";

            // Set default dates
            dtpInInventory.Value = DateTime.Now;
            dtpOutInventory.Value = DateTime.Now.AddYears(5);

            // Set default radio button
            rbStraightLine.Checked = true;
        }

        /// <summary>
        /// Add Item button click event - validates input and adds asset to inventory
        /// </summary>
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that title is not empty
                if (string.IsNullOrWhiteSpace(txbTitle.Text))
                {
                    MessageBox.Show("Please enter an item title.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbTitle.Focus();
                    return;
                }

                // Validate and parse start value
                if (!decimal.TryParse(txbStartValue.Text, out decimal startValue) || startValue < 0)
                {
                    MessageBox.Show("Please enter a valid positive number for Start Value.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbStartValue.Focus();
                    return;
                }

                // Validate and parse end value
                if (!decimal.TryParse(txbEndValue.Text, out decimal endValue) || endValue < 0)
                {
                    MessageBox.Show("Please enter a valid positive number for End Value.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbEndValue.Focus();
                    return;
                }

                // Validate that start value is greater than end value
                if (startValue <= endValue)
                {
                    MessageBox.Show("Start Value must be greater than End Value.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbStartValue.Focus();
                    return;
                }

                // Validate and parse life years
                if (!int.TryParse(txbLifeYears.Text, out int lifeYears) || lifeYears <= 0)
                {
                    MessageBox.Show("Please enter a valid positive integer for Life Years.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txbLifeYears.Focus();
                    return;
                }

                // Validate dates
                if (dtpInInventory.Value > dtpOutInventory.Value)
                {
                    MessageBox.Show("Date Out of Inventory must be after Date Into Inventory.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    dtpOutInventory.Focus();
                    return;
                }

                // Create appropriate depreciation object based on radio button selection
                DepreciationStraightLine asset;

                if (rbStraightLine.Checked)
                {
                    // Create straight-line depreciation object
                    asset = new DepreciationStraightLine();
                }
                else
                {
                    // Create double-declining balance depreciation object
                    asset = new DepreciationDoubleDeclining();
                }

                // Set properties from form controls
                asset.Title = txbTitle.Text.Trim();
                asset.StartValue = startValue;
                asset.EndValue = endValue;
                asset.LifeYears = lifeYears;
                asset.DateInInventory = dtpInInventory.Value;
                asset.DateOutInventory = dtpOutInventory.Value;

                // Add the asset to the listbox
                lbInventory.Items.Add(asset);

                // Clear form fields for next entry
                ClearFormFields();

                MessageBox.Show("Item added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while adding the item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Remove Item button click event - removes selected asset from inventory
        /// </summary>
        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if an item is selected
                if (lbInventory.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select an item to remove.", "No Selection",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirm deletion
                DialogResult result = MessageBox.Show("Are you sure you want to remove this item?",
                    "Confirm Removal", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Remove the selected item
                    lbInventory.Items.RemoveAt(lbInventory.SelectedIndex);

                    MessageBox.Show("Item removed successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while removing the item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// ListBox double-click event - loads selected asset details into form controls
        /// </summary>
        private void lbInventory_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                // Check if an item is selected
                if (lbInventory.SelectedIndex == -1)
                    return;

                // Get the selected asset
                DepreciationStraightLine asset = (DepreciationStraightLine)lbInventory.SelectedItem;

                // Load asset properties into form controls
                txbTitle.Text = asset.Title;
                txbStartValue.Text = asset.StartValue.ToString();
                txbEndValue.Text = asset.EndValue.ToString();
                txbLifeYears.Text = asset.LifeYears.ToString();
                dtpInInventory.Value = asset.DateInInventory;
                dtpOutInventory.Value = asset.DateOutInventory;

                // Set the appropriate radio button
                if (asset is DepreciationDoubleDeclining)
                {
                    rbDoubleDeclining.Checked = true;
                }
                else
                {
                    rbStraightLine.Checked = true;
                }

                // Optional: Remove the item after loading (so user can edit and re-add)
                // Uncomment the next line if you want this behavior
                // lbInventory.Items.RemoveAt(lbInventory.SelectedIndex);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while loading the item: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Calculate Total button click event - displays summary of all assets
        /// </summary>
        private void btnCalculateTotal_Click(object sender, EventArgs e)
        {
            try
            {
                // Check if there are any items in inventory
                if (lbInventory.Items.Count == 0)
                {
                    MessageBox.Show("No items in inventory. Please add items first.", "No Items",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Build summary report
                System.Text.StringBuilder summary = new System.Text.StringBuilder();
                summary.AppendLine("INVENTORY DEPRECIATION SUMMARY");
                summary.AppendLine("=".PadRight(80, '='));
                summary.AppendLine();
                summary.AppendLine($"Report Generated: {DateTime.Now:F}");
                summary.AppendLine();
                summary.AppendLine("ASSET DETAILS:");
                summary.AppendLine("-".PadRight(80, '-'));
                summary.AppendLine();

                decimal totalCurrentValue = 0;

                // Loop through each asset in inventory
                for (int i = 0; i < lbInventory.Items.Count; i++)
                {
                    DepreciationStraightLine asset = (DepreciationStraightLine)lbInventory.Items[i];

                    summary.AppendLine($"Item {i + 1}: {asset.Title}");
                    summary.AppendLine($"   Type: {(asset is DepreciationDoubleDeclining ? "Double-Declining Balance" : "Straight-Line")}");
                    summary.AppendLine($"   Original Value: {asset.StartValue:C}");
                    summary.AppendLine($"   Salvage Value: {asset.EndValue:C}");
                    summary.AppendLine($"   Useful Life: {asset.LifeYears} years");
                    summary.AppendLine($"   Annual Depreciation: {asset.AnnualDepreciation:C}");
                    summary.AppendLine($"   Date Acquired: {asset.DateInInventory:d}");
                    summary.AppendLine($"   Expected Disposal: {asset.DateOutInventory:d}");
                    summary.AppendLine($"   Current Book Value: {asset.CurrentValue:C}");
                    summary.AppendLine();

                    // Add to total
                    totalCurrentValue += asset.CurrentValue;
                }

                summary.AppendLine("=".PadRight(80, '='));
                summary.AppendLine($"TOTAL CURRENT VALUE OF ALL ASSETS: {totalCurrentValue:C}");
                summary.AppendLine($"Number of Assets: {lbInventory.Items.Count}");
                summary.AppendLine($"Average Current Value per Asset: {(lbInventory.Items.Count > 0 ? totalCurrentValue / lbInventory.Items.Count : 0):C}");
                summary.AppendLine("=".PadRight(80, '='));

                // Display summary in textbox
                txbSummary.Text = summary.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while calculating the summary: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Helper method to clear all form input fields
        /// </summary>
        private void ClearFormFields()
        {
            txbTitle.Clear();
            txbStartValue.Clear();
            txbEndValue.Clear();
            txbLifeYears.Clear();
            dtpInInventory.Value = DateTime.Now;
            dtpOutInventory.Value = DateTime.Now.AddYears(5);
            rbStraightLine.Checked = true;
            txbTitle.Focus();
        }
    }
}
