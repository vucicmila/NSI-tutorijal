import { useState } from "react";
import api from "../../api/api";
import AutorInfo from "../AutorInfo/AutorInfo";
import BookInfo from "../BookInfo/BookInfo";
import "./BookCard.css";

function BookCard({ knjiga }) {
  const [autorInfo, setAutorInfo] = useState(null);
  const [bookInfoOpen, setBookInfoOpen] = useState(false);

  const handleAutorClick = async () => {
    try {
      const res = await api.get(`/Autor/PreuzmiAutora?imeprez=${encodeURIComponent(knjiga.autor?.imePrezime)}`);
      setAutorInfo(res.data[0]);
    } catch (err) {
      console.error("Greška pri učitavanju autora:", err);
    }
  };

  const closeAutorModal = () => setAutorInfo(null);
  const openBookModal = () => setBookInfoOpen(true);
  const closeBookModal = () => setBookInfoOpen(false);

  return (
    <>
      <div className="bookcard-container" data-testid="book-card">
        <img
          src={`http://localhost:5016${knjiga.slika}`}
          alt={knjiga.naziv}
          className="bookcard-image"
        />

        <div className="bookcard-content" >
          <h3 className="bookcard-title">{knjiga.naziv}</h3>

          <p>
            <span>Autor:</span>{" "}
            <span data-testid="book-autor-link" className="bookcard-autor-link" onClick={handleAutorClick}>
              {knjiga.autor?.imePrezime}
            </span>
          </p>
          <p><span>Žanr:</span> {knjiga.zanr?.naziv}</p>
          <p><span>Izdavač:</span> {knjiga.izdavac}</p>

          <div className="bookcard-footer">
            <button data-testid="book-details-button" className="bookcard-btn" onClick={openBookModal}>Opširnije</button>
          </div>
        </div>
      </div>

      {autorInfo && <AutorInfo autor={autorInfo} onClose={closeAutorModal} />}
      {bookInfoOpen && <BookInfo knjiga={knjiga} onClose={closeBookModal} />}
    </>
  );
}

export default BookCard;
