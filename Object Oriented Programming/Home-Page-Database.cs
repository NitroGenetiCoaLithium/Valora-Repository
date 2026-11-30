namespace Object_Oriented_Programming
{
    public sealed class HomePageSessionRepository : SessionStateRepositoryBase
    {
        private readonly RecordHistoryRepository _historyRepository;

        public HomePageSessionRepository()
            : base(@"(localdb)\MSSQLLocalDB", "db_OOP1")
        {
            _historyRepository = new RecordHistoryRepository();
        }

        public override void SetSessionActiveState(string? userName, bool isActive)
        {
            if (isActive && !string.IsNullOrWhiteSpace(userName))
            {
                DatabaseInitializer.SetActiveUserByLogin(userName);
                _historyRepository.SyncActiveStatus(activeUserName: userName, isLoggedIn: true);
            }
            else
            {
                DatabaseInitializer.LogoutUser();
                _historyRepository.SyncActiveStatus(activeUserName: null, isLoggedIn: false);
            }
        }

        public void SignOutAndSyncRecords()
        {
            SetSessionActiveState(userName: null, isActive: false);
        }
    }
}