namespace EventEase
{
    public static class RouteConstants
    {
        public const string Home = "/";
        public const string NotFound = "/notfound";
        public static string EventDetails(Guid id) => $"/events/{id}";
        public static string EventRegister(Guid id) => $"/events/{id}/register";
    }
}
