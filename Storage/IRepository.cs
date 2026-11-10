using Library.Models;

namespace Library.Storage;
public interface IRepository {
  // робота зі списком
  LibraryData Load();
  // зберігаємо зміни
  void Save(LibraryData info);
}

public class LibraryData {
  public List<Book> Books { get; set; } = new();
  public List<Reader> Readers { get; set; } = new();
  public List<Loan> Loans { get; set; } = new();
}
