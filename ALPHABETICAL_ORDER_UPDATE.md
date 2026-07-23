# Rock Database Alphabetical Reordering

## Summary
All rocks, ores, and mineable minerals in the RockPropertiesDatabase have been reorganized into **strict alphabetical order by rock name**.

## Changes Made

### Previous Organization
The database was previously organized by type categories:
- IGNEOUS ROCKS
- SEDIMENTARY ROCKS (HARD, MEDIUM, SOFT)
- METAMORPHIC ROCKS (HARD, MEDIUM)
- ORE BODIES (HARD)
- ADDITIONAL MINERALS

### New Organization
All 27 entries are now in **alphabetical order by RockName**:

1. BASALT
2. BAUXITE
3. COAL
4. COPPER ORE (CHALCOPYRITE)
5. DOLERITE
6. DOLOMITE
7. GABBRO
8. GNEISS
9. GOLD ORE (QUARTZ HOSTED)
10. GRANITE
11. IRON ORE (HEMATITE)
12. LEAD ORE (GALENA)
13. LIMESTONE
14. MUDSTONE
15. NICKEL ORE (PENTLANDITE)
16. PHOSPHATE ROCK
17. POTASH
18. QUARTZITE
19. SALT (HALITE)
20. SANDSTONE
21. SCHIST
22. SHALE
23. SILTSTONE
24. SILVER ORE (ARGENTITE)
25. SLATE
26. URANIUM ORE (URANINITE)
27. ZINC ORE (SPHALERITE)

## Benefits

### User Experience
- **Easier Navigation**: Users can quickly find any rock/ore/mineral by scanning alphabetically
- **Predictable Location**: No need to remember rock type categories
- **Consistent Interface**: Dropdown lists and selections will display in alphabetical order
- **Improved Searchability**: Natural alphabetical ordering matches user expectations

### Code Maintenance
- **Simpler Structure**: Single organizational principle (alphabetical) instead of multiple categories
- **Easier Updates**: New entries can be inserted alphabetically without reorganizing categories
- **Clear Documentation**: Comment updated to "ALL ROCKS, ORES, AND MINERALS IN ALPHABETICAL ORDER"

## Impact on Features

### Form2 (Select Properties Range)
The rock selection listbox (`lstRocks`) now displays all entries in alphabetical order, making it easier for users to locate specific rocks.

### DataGridView Properties Display
When a rock is selected, the DataGridView displays:
- P-Wave Velocity (m/s)
- S-Wave Velocity (m/s)
- Poisson's Ratio (calculated)
- Density (kg/m³)

All property data remains intact and unchanged.

### Database Methods
The following methods continue to work as before:
- `GetRockTypes()` - Returns distinct rock types in alphabetical order
- `GetCategories()` - Returns distinct categories in alphabetical order
- `FilterByType()` - Filters rocks by type
- `FilterByCategory()` - Filters rocks by category
- `GetByName()` - Finds rock by name (case-insensitive)

## Build Status

✅ **Build Successful** - All changes compile without errors.

## Technical Details

### File Modified
- `RockPropertiesDatabase.cs` - Reordered all 27 RockPropertyData entries in the `InitializeDatabase()` method

### Properties Preserved
All rock properties remain unchanged:
- RockName, Alias, RockType, Category
- PWaveVelocity (Min, Typical, Max)
- SWaveVelocity (Min, Typical, Max)
- Density (Min, Typical, Max)
- StaticTensile (Min, Typical, Max)
- StaticCompressive (Min, Typical, Max)
- DynamicTensile (Min, Typical, Max)
- DynamicCompressive (Min, Typical, Max)

### Data Integrity
- No data values were changed
- No entries were added or removed
- Only the order of entries was modified
- All 27 rocks/ores/minerals are present and accounted for
