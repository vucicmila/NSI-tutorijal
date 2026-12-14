import { useState } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import "./AddRezervacija.css";

function AddRezervacija({ onClose, onSuccess }) {
  const [brojClanskeKarte, setBrojClanskeKarte] = useState("");
  const [isbn, setIsbn] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const handleSubmit = async () => {
    setError("");

    if (!brojClanskeKarte) {
      setError("Unesite broj članske karte!");
      return;
    }

    if (!isbn) {
      setError("Unesite ISBN knjige!");
      return;
    }

    try {
      setLoading(true);

      await api.post("/Rezervacija/DodajRezervaciju", {
        clanBrojClanskeKarte: Number(brojClanskeKarte),
        knjigaISBN: isbn.trim()
      });

      setLoading(false);
      onSuccess?.();
      onClose();
    } catch (err) {
      setLoading(false);

      let msg = "Greška pri dodavanju rezervacije.";

      if (err.response?.data) {
        const data = err.response.data;

        if (typeof data === "string") {
          msg = data;
        } else if (data.errors) {
          const firstKey = Object.keys(data.errors)[0];
          msg = data.errors[firstKey][0];
        } else if (data.title) {
          msg = data.title;
        }
      }

      setError(msg);
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={e => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dodavanje rezervacije</h2>
          <button className="modal-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="modal-form">
          <label>*Broj članske karte:</label>
          <input
            data-testid="add-rezervacija-broj-clanske-karte"
            value={brojClanskeKarte}
            onChange={e => setBrojClanskeKarte(e.target.value.replace(/\D/g, ""))}
            spellCheck={false}
          />

          <label>*ISBN knjige:</label>
          <input
            data-testid="add-rezervacija-isbn"
            value={isbn}
            onChange={e => setIsbn(e.target.value.replace(/\D/g, ""))}
            spellCheck={false}
          />
        </div>

        {error && (
          <div className="modal-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="modal-actions">
          <button
            data-testid="add-rezervacija-btn"
            className="modal-confirm"
            onClick={handleSubmit}
            disabled={loading}
          >
            Sačuvaj
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddRezervacija;
