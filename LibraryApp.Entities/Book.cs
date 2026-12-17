namespace LibraryApp.Entities
{
    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }
        public string ISBN { get; set; }
        public int? PublishYear { get; set; }
        public int AuthorId { get; set; }
        public string AuthorName { get; set; }
    }
}
