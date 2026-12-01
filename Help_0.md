# Rock/Ore Properties Database Analyzer - Complete User Guide

**Guide version:** 2026-11-30

## Purpose

The Rock/Ore Properties Database Analyzer calculates and organizes rock and ore engineering properties. It combines measured inputs, geological classifications, automatic calculations, local database storage, AI-assisted rock identification, graphing, clipboard tools, and Microsoft Excel export.

Use this guide for routine data entry, analysis, database management, and troubleshooting.

## Quick Start

1. Start the application.
2. Enter or select a rock or ore name.
3. Enter measured or estimated geology and physical properties.
4. Review the calculated results in the results panel.
5. Use **New**, **Add**, **Update**, or **Delete** to manage database records.
6. Use **Export to Excel** to save the complete record and calculated results.

The application recalculates related values when supported inputs change. A red or highlighted field indicates invalid, missing, or physically inconsistent data.

## Main Window

The main window is divided into these areas:

- Rock/Ore Information
- Geology and Structure
- Local Strength Values
- Dynamic Characteristics
- Calculate Wave Velocities from Modulus
- Calculate Modulus from Wave Velocities
- Saved Records
- Calculated Parameters
- Progress status
- Help and Excel export controls

## Rock/Ore Information

### Rock/Ore Name

Enter the identifying name for the rock or ore.

Examples:

- Granite
- Fine-Grained Granite
- Magnetite Ore
- Copper Ore - Chalcopyrite
- Site-A Sandstone

The rock name is used by saved records and Excel worksheets. Use a clear, consistent naming convention.

### Other Alias

Enter alternative names or common abbreviations for the rock or ore.

Examples:

- Granitic Rock
- Site 1 Basalt
- Fe Ore

### Rock/Ore Type

Select or enter the classification for the material:

- Igneous
- Sedimentary
- Metamorphic
- Ore
- Other, when supported

### Source

Document where the property data came from, for example:

- Laboratory test report
- Drill core log
- Published reference
- Geological survey
- On-site measurement
- AI-assisted estimate

### AI Rock/Ore Type Assistance

Use the **A** button beside the Rock/Ore Name field to open the AI Rock/Ore Property Estimator.

The estimator can:

- Suggest a rock or ore type
- Provide representative property ranges
- Estimate RMR, RQD, JRC, density, and related parameters
- Generate and help populate a property result set

AI estimates are starting values, not substitutes for field or laboratory measurements. Review every suggested value before saving it.

When the AI or database property selector opens, filter by rock type or category, select a rock or ore, and choose one of these ranges:

- **Minimum (Conservative):** Lower representative values.
- **Typical (Recommended):** Typical or expected values.
- **Maximum (Optimistic):** Upper representative values.

Select **OK** to apply the selected range or **Cancel** to leave the form unchanged.

## Geology and Structure

### Rock Mass Rating (RMR)

RMR ranges from 0 to 100 and describes the overall quality of the rock mass.

- 81-100: Very good rock
- 61-80: Good rock
- 41-60: Fair rock
- 21-40: Poor rock
- 0-20: Very poor rock

### Rock Quality Designation (RQD)

RQD is a percentage from 0 to 100. It represents the proportion of intact core pieces meeting the application's reporting criteria.

- Higher RQD generally indicates better rock mass quality.
- Typical values range from 0% for highly fractured rock to 100% for intact core recovery.

### Joint Roughness Coefficient (JRC)

JRC describes the roughness of a discontinuity or joint surface.

- Lower values indicate smoother joints.
- Higher values indicate rougher, more irregular joints.
- Review field measurements or direct observations before relying on an estimate.

Use the **A** buttons beside RMR, RQD, and JRC to open their corresponding estimation interfaces.

The graphical RMR interface offers rock-mass designation selections such as Massive, Very Blocky, Blocky, Laminated, and Disintegrated. Selecting a designation provides associated RMR and range-based RQD and JRC estimates. Review and apply these estimates as starting values rather than replacing measured site data.

### Bulk Density

Enter density in kg/m³. Density is linked to other calculation groups and should be internally consistent across all relevant fields.

Typical ranges:

- Sedimentary rocks: approximately 2,000-2,800 kg/m³
- Igneous rocks: approximately 2,400-3,100 kg/m³
- Metamorphic rocks: approximately 2,400-3,200 kg/m³
- Metal ores: commonly 3,500-8,000 kg/m³ or higher

### Specific Volume

Specific volume is displayed in mL/gm and is calculated from bulk density. It is normally read-only and updates when density changes.

### Weight Strength (WS - 100)

Enter the Weight Strength value as a numeric geology parameter. WS - 100 is stored with the saved record and exported to Excel. Use measured or approved reference values and keep the unitless value consistent with the project source.

### Slope and Intercept (K)

Enter the slope (m) and intercept (K) values used by distance-versus-scaled-distance plotting and related correlations.

Use **Graph Scaled Distance** to visualize the relationship represented by the stored slope and intercept.

## Local Strength Values

### Static Tensile Strength - UTS

Enter the laboratory-measured uniaxial tensile strength in MPa.

### Static Compressive Strength - UCS

Enter the laboratory-measured uniaxial compressive strength in MPa.

### Dynamic Tensile Strength

This is a calculated tensile strength adjusted for dynamic loading conditions and elastic behavior.

### Dynamic Compressive Strength

This is a calculated compressive strength adjusted for dynamic loading conditions and elastic behavior.

### In-Situ Tensile Strength

This is the estimated in-situ tensile strength, accounting for geological and structural parameters such as RMR, RQD, JRC, fracture index, and rock mass condition.

### In-Situ Compressive Strength

This is the estimated in-situ compressive strength under natural rock mass conditions. Values may be lower than laboratory strengths because joints, weathering, fractures, and confinement are considered.

## Dynamic Characteristics

### Young's Modulus

Young's modulus describes rock stiffness in GPa.

- Low values indicate a more flexible or weakly confined rock mass.
- High values indicate a stiffer, mechanically competent material.

### Bulk Modulus

The bulk modulus describes resistance to uniform volume compression.

### Shear Modulus

The shear modulus describes resistance to shape or shear deformation.

### Dynamic Poisson's Ratio

Poisson's ratio is dimensionless and describes lateral strain relative to axial strain.

Typical rock values are approximately 0.05 to 0.40, with many competent rocks near 0.20 to 0.30.

### Fracture Index

The fracture index describes relative fracturing or breakage behavior based on elastic properties and Poisson's ratio.

Interpret the result together with RMR, RQD, JRC, weathering, and field observations.

### P-Wave and S-Wave Velocities

- P-wave velocity is the compressional wave speed.
- S-wave velocity is the shear wave speed.
- P-wave velocity is normally greater than S-wave velocity.
- Values are entered or calculated in meters per second (m/s).

## Calculate Wave Velocities from Modulus

Use this group when you know:

- Bulk density
- Young's modulus
- Poisson's ratio
- Distance to the open face

Enter the inputs and click **Calculate**.

The results can include:

- P-wave velocity
- S-wave velocity
- Related dynamic properties
- Distance-adjusted or travel-time calculations, when applicable

Use **Clear All** to reset only this calculation group.

### Interpreting the Result

Higher P-wave and S-wave velocities generally correspond to stiffer, denser rock. Lower velocities can indicate weathering, porosity, damage, fracturing, or weak rock mass conditions.

## Calculate Modulus from Wave Velocities

Use this group when measured or estimated P-wave and S-wave velocities are available.

Required inputs:

- Bulk density
- P-wave velocity
- S-wave velocity
- Distance to the open face

Click **Calculate** to derive elastic moduli and related dynamic properties.

Use **Clear All** to reset only the wave-velocity calculation fields.

### Expected Physical Relationships

- P-wave velocity must normally exceed S-wave velocity.
- Density must be positive.
- Unrealistically close P-wave and S-wave values can produce unstable or invalid Poisson's ratio values.
- Confirm units before calculation: density in kg/m³ and velocities in m/s.

## Saved Records

### Saved Records Dropdown

Select a saved rock or ore from the **Saved Records** dropdown to load all of its stored fields and calculations.

Loading a record may also restore:

- Rock and ore identification
- Geological parameters
- Density values
- Strength properties
- Elastic properties
- P-wave and S-wave velocities
- Source information
- Calculated dynamic and in-situ values

### New

Click **New** to prepare a new blank record.

- It clears or resets form fields.
- It does not delete existing database records.
- It does not save a record until **Add** is clicked.

### Add

Use **Add** to save a new rock or ore record.

Before saving:

1. Enter the rock or ore name.
2. Enter RMR, RQD, and JRC values.
3. Add measured or estimated properties.
4. Review all calculated values.
5. Click **Add**.

The application normally verifies required fields and duplicate rock names before saving.

### Update

Use **Update** to save changes to the currently selected record.

Use Update when:

- Correcting an entry
- Adding laboratory results
- Replacing estimates with measured values
- Updating source information
- Refining RMR, RQD, or JRC

Review changed fields before selecting Update.

### Delete

Use **Delete** to permanently remove the selected database record.

A confirmation prompt appears before deletion. Once confirmed, the record cannot be restored using the application. Export important records to Excel or back up the database before deleting them.

## Unsaved Changes

The application can highlight or track changed fields so that modifications are visible before the record is saved.

Before closing or loading another record:

- Review highlighted or red fields.
- Select **Update** to save changes to an existing record.
- Select **New** and **Add** to create a separate record.
- Recheck all data if a change was made accidentally.

## Excel Export

### Exporting a Record

1. Select or enter the record to export.
2. Click **Export to Excel**.
3. Choose the workbook location or confirm the existing workbook behavior.
4. Wait for the progress bar to complete.
5. Open the workbook if prompted.

The export can include:

- Rock/ore identification
- Geology and structure values
- Strength properties
- Elastic properties
- Wave velocities
- Fracture and decay values
- Calculated results
- Unit labels

### Multiple Exports

The application can add a new worksheet to an existing workbook or create a new workbook, depending on file selection and workbook state.

Use descriptive rock or ore names because worksheet names may be derived from the selected record name.

### Excel Requirements

- Microsoft Excel must be installed for COM automation.
- The destination workbook must not be locked or in use.
- If Excel is already open, the application may reuse or open the workbook according to the selected export workflow.
- Invalid or protected paths may prevent export.

## Progress Bar

A red progress bar appears during operations that may take longer, such as:

- Export to Excel
- Database save, update, and delete operations
- AI or external data operations

The progress bar uses a 0-100 percentage scale and is reset to 0 before an operation begins. It is brought to the front and refreshed while progress changes. Percentage updates are clamped to the 0-100 range, and the visible bar is reset to 0 and hidden when the operation completes or fails.

The custom progress-bar implementation uses owner painting, a standard horizontal Windows progress-bar frame, and the control's foreground color for the fill. Its default fill color is red.

## Graphs

### Graph Scaled Distance

Use **Graph Scaled Distance** to visualize correlation data derived from:

- Slope (m)
- Intercept (K)
- Distance or scaled-distance values

Use the graph to review trends, compare values, and identify possible entry errors. Graphs are supporting analysis tools and do not replace engineering review.

## Database Information

### Database Storage

The application uses a SQLite database to store saved records.

The database may include:

- Rock/Ore name and alias
- Rock/Ore type and source
- Geology values
- Density and volume values
- Strength values
- Elastic properties
- Wave velocities
- Calculated values
- Record creation and modification dates

### Backup

To protect data:

1. Close the application.
2. Locate the application data or database folder.
3. Copy the database file to a secure backup location.
4. Keep dated backup copies.

To restore a backup:

1. Close all running instances of the application.
2. Replace the active database file with the approved backup.
3. Restart the application.

Do not replace a database file while the application is running.

## Help System

Click **Help** to open the built-in help documentation window.

The help window provides:

- A searchable topic list
- User guide topics
- Rock mechanics terminology
- Formula references
- Complete manual sections
- Database guidance

Use **Search** to find topics by keyword or press Enter in the search field.

Use **Clear** to restore all help topics.

## Recommended Workflow

For the most reliable results:

1. Identify the rock or ore clearly.
2. Record its source and provenance.
3. Enter measured geology values before estimates.
4. Verify density units.
5. Verify P-wave and S-wave units and relationship.
6. Review static and dynamic strength fields.
7. Review dynamic characteristics.
8. Compare results with the rock type and field conditions.
9. Resolve warning or invalid values.
10. Save only reviewed values.
11. Export important records to Excel.
12. Back up the database regularly.

## Field Validation and Units

| Property | Units | Common Validation |
|---|---:|---|
| Density | kg/m³ | Positive value |
| P-Wave Velocity | m/s | Positive value; normally greater than S-wave |
| S-Wave Velocity | m/s | Positive value |
| Young's Modulus | GPa | Positive value |
| Bulk Modulus | GPa | Positive value |
| Shear Modulus | GPa | Positive value |
| Poisson's Ratio | Dimensionless | Physically acceptable range |
| RMR | 0-100 | Within rating range |
| RQD | 0-100% | Within percentage range |
| JRC | 0-20 | Within roughness range |
| Tensile Strength | MPa | Non-negative or positive, depending on use |
| Compressive Strength | MPa | Positive value |
| Distance | m | Non-negative value |

## Troubleshooting

### Add or Update Cannot Proceed

Check:

- Rock/Ore Name is not blank.
- RMR, RQD, and JRC are present.
- Numeric fields contain valid numbers.
- The selected operation targets an existing record for Update or Delete.
- An existing duplicate name does not conflict with Add rules.

### Results Are Unrealistic

Check:

- Density units are kg/m³.
- P-wave and S-wave units are m/s.
- P-wave velocity is greater than S-wave velocity.
- Poisson's ratio is physically reasonable.
- RMR, RQD, and JRC are in valid ranges.
- Estimates have not been mistaken for measured values.

### Calculated Fields Do Not Update

Try:

- Leaving or changing the source field to trigger recalculation.
- Reviewing whether circular or read-only fields are intentionally protected.
- Selecting a saved record and reloading it.
- Restarting the application if a dependent calculation remains stale.

### Rock/Ore Type Values Do Not Populate

Check:

- The rock name is spelled consistently.
- An internet or AI connection is available if using AI-assisted estimates.
- Local database records are available as a fallback.
- Any optional OpenAI configuration or API setting is valid.

### Excel Export Fails

Check:

- Microsoft Excel is installed.
- The destination file is not open in an exclusive mode.
- The destination folder is writable.
- The workbook or worksheet is not protected.
- The selected file path is valid.
- A running Excel process is not blocking automation.

### Database Record Is Missing

Check:

- The application is using the expected database file.
- The record was not deleted.
- The database is not open from another copy or location.
- The form was not only cleared by New rather than saved.

### Progress Bar Remains Visible

Wait for the active operation to finish. If an error occurred, close the message dialog and verify:

- Excel export state
- Database accessibility
- Disk and network paths
- External service availability

Restart the application if the interface remains blocked.

## Best Practices

- Use consistent naming conventions.
- Record the source of every value.
- Prefer laboratory or field measurements over estimates.
- Review AI and database estimates before saving.
- Keep RMR, RQD, and JRC internally consistent.
- Export important results to Excel.
- Back up the SQLite database regularly.
- Do not delete records until the data has been archived.
- Recheck units when results appear outside expected ranges.
- Use the progress bar and validation messages as operational feedback.

## Summary

The complete workflow is:

1. Identify the rock or ore.
2. Enter or estimate physical and geological properties.
3. Calculate dynamic and in-situ characteristics.
4. Review results and validate units.
5. Save, update, or delete database records.
6. Export results to Excel.
7. Preserve and back up the database.

For topic-specific details, use the searchable Help window and formula or rock mechanics reference sections.
