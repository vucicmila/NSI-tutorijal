import BookCard from "../BookCard/BookCard";
import "./BookList.css";

function BookList({ knjige }) {
  if (!knjige || knjige.length === 0) return null;

  return (
    <div className="books-grid" data-testid="books-grid">
      {knjige.map(k => (
        <BookCard key={k.id} knjiga={k} />
      ))}
    </div>
  );
}

export default BookList;
