namespace WebshopApp.Models
{
    public enum  Category
    {
        Electronics =1,
        Perifery =2,
        Softwere =3,
        Miscellaneous = 4
    }
    public enum  OrderStatus
    {
        In_progress=1,
        Shipped=2,
        Delivered=3,
        Canceled = 4
    }
    public static class EnumExtensions
    {
        public static string ToFrienndlyString(this OrderStatus status) => status switch
        {
            OrderStatus.In_progress => "In Progress",
            OrderStatus.Shipped => "Shipped",
            OrderStatus.Delivered => "Delivered",
            OrderStatus.Canceled => "Canceled",
            _ => status.ToString()
        };
    }
}