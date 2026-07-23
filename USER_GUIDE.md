# Rock/Ore Properties Analyzer - How to Use

## Getting Started

### Opening the Application
1. Double-click the Rock/Ore Properties Analyzer icon
2. The main window will open showing input fields for rock properties
3. Click the **Help** button at any time to access this guide and rock mechanics definitions

---

## Basic Usage

### Adding a New Rock or Ore

1. **Enter Basic Information**
   - Type the rock or ore name in the **Rock/Ore Name** field (required)
   - Optionally add an **Other Alias** for alternative names
   - Select the **Rock/Ore Type** from the dropdown (Igneous, Metamorphic, Sedimentary, Ore)
   - Add an **Information Source** if desired

2. **Use the Rock Type Estimator** (Optional but Recommended)
   - After entering the rock name, click **Estimate Values**
   - The system will suggest typical values for RMR, RQD, and JRC based on the rock type
   - Review the suggested values in the grid
   - Click **Apply Values** to automatically fill in the geology fields

3. **Enter or Verify Geology Parameters** (Required)
   - **RMR** (Rock Mass Rating): Enter a value from 0-100
   - **RQD** (Rock Quality Designation): Enter a percentage from 0-100
   - **JRC** (Joint Roughness Coefficient): Enter a value from 0-20
   - All three fields are required before you can save the record

4. **Enter Physical Properties**
   - **Bulk Density**: The density of the rock in kg/m³
   - **Specific Density**: The ratio of rock density to water density
   - Enter either value; the other will calculate automatically

5. **Enter Strength Values** (if known)
   - **Static Tensile Strength**: Laboratory tensile test result (MPa)
   - **Static Compressive Strength**: Laboratory compression test result (MPa)
   - The system will calculate dynamic and in-situ strengths automatically

6. **Enter Elastic Properties** (if known)
   - **Young's Modulus**: Rock stiffness (GPa)
   - **Poisson's Ratio**: Lateral strain ratio (typically 0.1 to 0.5)
   - **Bulk Modulus**: Resistance to uniform compression (GPa)
   - **Shear Modulus**: Resistance to shear (GPa)

7. **Enter Wave Properties** (if available)
   - **P-Wave Velocity**: Primary wave speed (m/s)
   - **S-Wave Velocity**: Secondary wave speed (m/s)
   - The system can calculate wave velocities from elastic properties and vice versa

8. **Save the Record**
   - Click **Add to Database** (or **Update** if editing an existing record)
   - The system will verify that RMR, RQD, and JRC are filled in
   - Your record is now saved

---

## Database Actions Guide

### Understanding the Database Buttons

The application uses four main buttons to manage your rock and ore data:

- **New** - Clears all fields to start a fresh record
- **Add** - Saves a new record to the database
- **Update** - Modifies an existing record
- **Delete** - Removes a record from the database

### Viewing Saved Records

**Using the Dropdown**
- At the top of the form, you'll see a dropdown menu
- Click the dropdown to view all saved rocks and ores
- Select any item to load its complete data
- All fields automatically populate when you select a record

**What Gets Loaded**
When you select a saved record, the system loads:
- Rock identification (name, alias, type, source)
- Geology parameters (RMR, RQD, JRC, density)
- Strength values (static, dynamic, in-situ)
- Elastic properties (Young's Modulus, Poisson's Ratio, etc.)
- Wave properties (P-wave and S-wave velocities)
- All calculated results

### Adding a New Record

**Step-by-Step Process**
1. Click **New** to clear all fields and start fresh
2. Fill in the required fields:
   - Rock/Ore Name (must be unique)
   - RMR, RQD, and JRC values
3. Add any optional data (strengths, elastic properties, etc.)
4. Click **Add to Database**

**Validation Rules**
Before the record is saved, the system checks:
- Rock name is not empty
- Rock name doesn't already exist in the database
- RMR, RQD, and JRC fields are filled in
- If validation fails, you'll see an error message explaining what's needed

**What Happens on Save**
- A progress bar appears showing save status
- The new record is written to the SQLite database
- The dropdown refreshes to include your new record
- Your new record automatically becomes the selected item

### Updating an Existing Record

**When to Update**
Use Update when you need to:
- Correct data entry errors
- Add newly measured properties
- Refine estimated values with actual test results
- Update source information

**Update Process**
1. Select the record from the dropdown
2. Make your changes to any fields
3. Click **Update**
4. The changes are immediately saved to the database

**Important Notes**
- You can change any field except the Rock/Ore Name
- To rename a rock, you must delete and recreate the record
- Updated records maintain their position in the dropdown
- All recalculations happen automatically

### Deleting a Record

**Deletion Process**
1. Select the record you want to remove from the dropdown
2. Click **Delete**
3. A confirmation dialog appears
4. Click **Yes** to permanently delete or **No** to cancel

**What Gets Deleted**
- The entire record is removed from the database
- This action cannot be undone
- The dropdown list refreshes immediately
- If other records exist, the first one becomes selected

**Safety Tips**
- Double-check you've selected the correct record before deleting
- Consider exporting important records to Excel before deletion
- The confirmation dialog shows the rock name - verify it's correct

### Starting Fresh

**Using the New Button**
- Click **New** to clear all input fields
- This does NOT delete any database records
- Use this to prepare for entering a new rock or ore
- Any unsaved changes in the current form are lost

**When to Use New vs. Clear**
- Use **New** when starting a completely new record
- The **Clear** buttons in the calculator groups only clear their specific sections
- **New** clears everything except the dropdown selection

---

## Using Calculations

### Automatic Calculations
The system automatically calculates many properties for you:

- **Dynamic strengths** are calculated from static strengths
- **In-situ strengths** are calculated using RMR, RQD, and JRC values
- **Fracture Index** is calculated from RQD and JRC
- **Wave velocities** can be calculated from elastic properties
- **Elastic properties** can be calculated from wave velocities

### Triggering Calculations
Most calculations happen automatically when you:
- Enter or change values in related fields
- Apply estimated values from the Rock Type Estimator
- Select a saved record from the dropdown

### Understanding Color Codes
- **Black text**: Normal values
- **Orange text**: Warning - value may be outside expected range
- **Red text**: Error - value violates a physical constraint or is invalid

---

## Exporting Data

### Excel Export
1. Enter or select the rock data you want to export
2. Click **Export to Excel**
3. A new Excel worksheet will be created with all the data
4. Multiple exports will add new sheets to the same Excel workbook
5. Each sheet is named after the rock/ore name

---

## Tips and Best Practices

### Required Fields
Before saving, you must provide:
- Rock/Ore Name
- RMR (Rock Mass Rating)
- RQD (Rock Quality Designation)  
- JRC (Joint Roughness Coefficient)

The system will remind you if these are missing.

### Using the Rock Type Estimator
- The estimator provides typical values based on rock type
- These are starting points - adjust based on your specific samples
- The "Most Likely" column shows the recommended middle value
- Min and Max show the typical range for that rock type

### Data Entry Order
Recommended order for best results:
1. Rock name and type
2. Use Estimate Values → Apply Values
3. Verify geology parameters (RMR, RQD, JRC)
4. Add physical properties (density)
5. Add strength values
6. Add elastic and wave properties
7. Review calculated results
8. Save to database

### Field Dependencies
Some fields affect others:
- Bulk Density and Specific Density sync with each other
- Young's Modulus affects wave velocity calculations
- RMR, RQD, and JRC affect in-situ strength calculations
- Static strengths affect dynamic strength calculations

## Troubleshooting Database Actions

### Common Error Messages

**"Rock name already exists in the database"**
- You're trying to add a record with a name that's already saved
- Solution: Use a different name or select the existing record and click Update

**"Please fill in all required fields"**
- RMR, RQD, or JRC is empty
- Solution: Enter values for all three geology parameters before saving

**"Rock name cannot be empty"**
- The Rock/Ore Name field is blank
- Solution: Enter a name for your rock or ore

**"No record selected"**
- You clicked Update or Delete without selecting a record
- Solution: Choose a record from the dropdown first

### Database File Location

**Where Your Data Is Stored**
- The database file is named `RockOreProperties.db`
- It's located in the same folder as the application
- This is a SQLite database file

**Backing Up Your Data**
To create a backup:
1. Close the application
2. Navigate to the application folder
3. Copy `RockOreProperties.db` to a safe location
4. To restore, replace the file with your backup copy

**Moving the Database**
If you need to transfer your data:
1. Close the application on both computers
2. Copy `RockOreProperties.db` from the source
3. Paste it in the application folder on the destination
4. Restart the application

### Performance Tips

**Keeping the Dropdown Responsive**
- The dropdown loads all records on startup
- With many records (100+), initial load may take a moment
- Once loaded, switching between records is instant

**Database Maintenance**
- The SQLite database file grows as you add records
- Deleting records frees up space
- The database self-maintains; no manual optimization needed

**Data Integrity**
- Each save operation is a complete transaction
- If the application crashes, your last completed save is preserved
- Partial saves don't corrupt the database

### Database Best Practices

**Naming Conventions**
- Use descriptive, consistent names (e.g., "Granite - Pink Coarse")
- Include location if relevant (e.g., "Basalt - Nevada Site 1")
- Avoid special characters that may cause issues: \ / : * ? " < > |
- Keep names under 100 characters for readability

**Using the Alias Field**
- Add alternative names or common misspellings
- Include mineralogical names (e.g., alias "Chalcopyrite" for "Copper Ore")
- Separate multiple aliases with commas
- This helps when searching or referencing rocks later

**Data Quality**
- Enter measured values when available rather than estimates
- Use the Rock Type Estimator as a starting point, not final values
- Document your information source for traceability
- Update records when you get better data from testing

**Organization Strategies**
- Group related rocks by adding prefixes (e.g., "Site-A: Sandstone")
- Use the Rock Type field consistently
- Regular exports to Excel provide searchable archives
- Consider deleting test/practice records periodically

**Workflow Recommendations**
1. Start with basic identification (name, type)
2. Add geology parameters (RMR, RQD, JRC)
3. Save the record early - you can update it later
4. Add detailed properties as testing provides data
5. Update rather than delete and recreate when correcting data

---

## Getting Help

### Built-in Help
Click the **Help** button to access:
- This usage guide
- Rock mechanics term definitions
- Quick reference information

---

## Understanding Error Messages
If you see a warning or error:
- Read the message carefully
- Check that required fields are filled in
- Verify values are within reasonable ranges
- Check color-coded fields for validation hints

---

## Closing the Application

When you close the application:
- The system checks for unsaved changes
- If changes exist, you'll be prompted to save
- Your data is stored locally in a SQLite database
- The database file is in the same folder as the application

---

## Need More Information?

For detailed definitions of rock mechanics terms (RMR, RQD, JRC, Young's Modulus, etc.), select **"Rock Mechanics Terms"** from the help topics dropdown.
