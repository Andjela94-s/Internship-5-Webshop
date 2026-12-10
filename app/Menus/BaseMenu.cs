namespace WebshopApp.Menus
{
    public abstract class BaseMenu
    {
        public abstract void Display();

        protected void RenderHeader(string title)
        {
            Console.Clear();
            Console.WriteLine($"========== {title} ================\n");
        }
    }
}