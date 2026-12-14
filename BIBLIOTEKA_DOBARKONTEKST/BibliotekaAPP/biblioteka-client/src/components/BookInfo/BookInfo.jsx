import React, { useEffect, useState } from "react";
import api from "../../api/api";
import AddRezervacija from "../AddRezervacija/AddRezervacija";
import "./BookInfo.css";

function BookInfo({ knjiga, onClose }) {
  const [brojDostupnih, setBrojDostupnih] = useState(null);
  const [showRezervacija, setShowRezervacija] = useState(false);

  useEffect(() => {
    const fetchBrojDostupnih = async () => {
      try {
        const res = await api.get(`/Knjiga/BrojDostupnihPrimeraka/${encodeURIComponent(knjiga.isbn)}`);
        setBrojDostupnih(res.data.brojDostupnihPrimeraka);
      } catch (err) {
        console.error("Greška pri učitavanju broja dostupnih primeraka:", err);
        setBrojDostupnih("/"); 
      }
    };

    fetchBrojDostupnih();
  }, [knjiga.isbn]);

  if (!knjiga) return null;

  return (
    <>
      <div className="bookinfo-overlay" data-testid="bookinfo-overlay" onClick={onClose}>
        <div className="bookinfo-modal" onClick={(e) => e.stopPropagation()}>
          <button className="bookinfo-close" onClick={onClose}>×</button>

          <h2>{knjiga.naziv}</h2>
          <p><span>Autor:</span> {knjiga.autor?.imePrezime}</p>
          <p><span>Žanr:</span> {knjiga.zanr?.naziv}</p>
          <p><span>Izdavač:</span> {knjiga.izdavac}</p>
          <p><span>Godina izdavanja:</span> {knjiga.godinaIzdavanja}.</p>
          <p><span>Broj strana:</span> {knjiga.brojStrana}</p>
          <p><span>Jezik:</span> {knjiga.jezik}</p>
          <p><span>ISBN:</span> {knjiga.isbn}</p>
          <p><span>Broj dostupnih primeraka:</span> {brojDostupnih !== null ? brojDostupnih : "Učitavanje..."}</p>
          <p><span>Opis:</span> {knjiga.opis}</p>

          {brojDostupnih === 0 && (
            <div className="bookinfo-rezervacija">
              <p className="bookinfo-rezervacija-napomena">
                Trenutno nema dostupnih primeraka ove knjige.
              </p>
              <button
                data-testid="book-rezervisi-button"
                className="bookinfo-rezervacija-btn"
                onClick={() => setShowRezervacija(true)}
              >
                Rezerviši knjigu
              </button>
            </div>
          )}
        </div>
      </div>

      {showRezervacija && (
        <AddRezervacija
          knjiga={knjiga}
          onClose={() => setShowRezervacija(false)}
        />
      )}
    </>
  );
}

export default BookInfo;
