import React, { useEffect, useState } from "react";
import { formatDate } from "../../helper/Helper";
import api from "../../api/api";
import "./BookInfo.css";

function BookInfo({ knjiga, onClose }) {
  const [brojDostupnih, setBrojDostupnih] = useState(null);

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
    <div className="bookinfo-overlay"  data-testid="bookinfo-overlay" onClick={onClose}>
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
      </div>
    </div>
  );
}

export default BookInfo;
