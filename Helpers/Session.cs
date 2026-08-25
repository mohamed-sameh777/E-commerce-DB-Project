namespace ECommerceApp.Helpers
{
    public static class Session
    {
        public static int CustomerID { get; set; } = 0;
        public static string CustomerFullName { get; set; } = "";
        public static int CartID { get; set; } = 0;
        public static bool IsLoggedIn => CustomerID > 0;

        public static void Clear()
        {
            CustomerID = 0;
            CustomerFullName = "";
            CartID = 0;
        }
    }
}