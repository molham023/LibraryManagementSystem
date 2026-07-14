namespace LibraryManagementSystem
{
    class Book
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Author { get; set; }

        public string Category { get; set; }

        public int PublishYear { get; set; }

        public bool IsAvailable { get; set; }

        public Book(
            int id,
            string title,
            string author,
            string category,
            int publishYear)
        {
            Id = id;
            Title = title;
            Author = author;
            Category = category;
            PublishYear = publishYear;
            IsAvailable = true;
        }
    }
}