using System;

namespace LibraryManagementSystem
{
    class BorrowRecord
    {
        public int BookId { get; set; }

        public string BorrowerName { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public BorrowRecord(
            int bookId,
            string borrowerName)
        {
            BookId = bookId;
            BorrowerName = borrowerName;
            BorrowDate = DateTime.Now;
            ReturnDate = null;
        }
    }
}