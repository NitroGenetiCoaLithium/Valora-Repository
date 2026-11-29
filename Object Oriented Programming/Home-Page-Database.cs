namespace Object_Oriented_Programming
{
    public sealed class HomePageSessionRepository : SqlServerServiceBase
    {
        private readonly RecordHistoryRepository _historyRepository;

        public HomePageSessionRepository()
            : base(@"(localdb)\MSSQLLocalDB", "db_OOP1")
        {
            _historyRepository = new RecordHistoryRepository();
        }

        public void SignOutAndSyncRecords()
        {
            DatabaseInitializer.LogoutUser();
            _historyRepository.SyncActiveStatusWithLogInfos();
        }
    }
}