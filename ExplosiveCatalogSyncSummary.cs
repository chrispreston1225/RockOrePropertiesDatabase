namespace RockOrePropertiesDatabase
{
    public class ExplosiveCatalogSyncSummary
    {
        public bool SourceDatabaseFound { get; set; }
        public string SourceDatabasePath { get; set; }
        public int TotalProductsRead { get; set; }
        public int ExcludedMilitaryCount { get; set; }
        public int ExcludedInitiatingCount { get; set; }
        public int ImportedOrUpdatedCount { get; set; }
        public string ErrorMessage { get; set; }
    }
}
