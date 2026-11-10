using Library.Models;

namespace Library.Services;
public interface ILibraryService {
  // робота зі списком
  void AddBook(Book volume);
  // основна логіка
  void UpdateBook(Book volume);
  // тут рахуємо
  void RemoveBook(string code);
  // тут рахуємо
  void AddReader(Reader member);
  // зберігаємо зміни
  void UpdateReader(Reader member);
  // тут рахуємо
  void RemoveReader(int ticketNum);
  // робота зі списком
  Loan IssueBook(string code, int ticketNum, DateTime nowVal);
  // шукаємо потрібне
  decimal ReturnBook(int rentalId, DateTime nowVal);
  // виводимо результат
  IReadOnlyList<Book> SearchBooks(string? textVal, int? yr, string? category, string orderBy);
}
