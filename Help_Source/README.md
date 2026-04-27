# Help Source Files

This folder contains the source files for help documentation authoring.

## DrExplain Project Files

Place your DrExplain project files (.drexplain) in this folder.

## Export Configuration

Configure DrExplain to export compiled help files to the `Help\` folder:
- **Export Path**: `..\Help\`
- **Supported Formats**: 
  - CHM (Compiled HTML Help)
  - HTML
  - PDF
  - WebHelp

## Workflow

1. Create and edit help content in DrExplain (files in this folder)
2. Export compiled output to `..\Help\` folder
3. The Help folder contents will be deployed with the application
4. This Help_Source folder is for authoring only and may be excluded from deployment

## Version Control

Consider whether to commit DrExplain project files to Git:
- **Commit**: If collaborating on documentation with team
- **Exclude**: If working solo and want to keep repository lean (add to .gitignore)
