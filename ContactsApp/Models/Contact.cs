namespace ContactsApp.Models
{
    public class Contact
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        // Just the image file name in Resources/Images (e.g. "avatar1.png")
        public string Photo { get; set; } = string.Empty;
    }
}