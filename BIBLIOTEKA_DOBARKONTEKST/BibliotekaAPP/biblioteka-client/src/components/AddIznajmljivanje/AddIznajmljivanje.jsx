import { useState, useEffect } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import "./AddIznajmljivanje.css";

function AddIznajmljivanje({ onClose, onSuccess, brojClanske, clan }) {
  const [inventarskiBroj, setInventarskiBroj] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    setInventarskiBroj("");
  }, [brojClanske, clan]);

  const handleSubmit = async () => {
    setError("");

    if (!inventarskiBroj) {
      setError("Unesite inventarski broj primerka!");
      return;
    }

    try {
      setLoading(true);

      await api.post("/Iznajmljivanje/DodajIznajmljivanje", {
        clanBrojClanskeKarte: Number(brojClanske),
        primerakInventarskiBroj: inventarskiBroj
      });

      setLoading(false);
      onSuccess?.();
      onClose();
    } catch (err) {
      setLoading(false);
      setError(err.response?.data || "Greška pri dodavanju iznajmljivanja");
    }
  };

  return (
    <div className="modal-overlay" onClick={onClose}>
      <div className="modal" onClick={(e) => e.stopPropagation()}>
        <div className="modal-header">
          <h2>Dodavanje iznajmljivanja</h2>
          <button className="modal-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="modal-form">
          <label>Broj članske karte:</label>
          <input data-testid="add-iznajmljivanje-broj-clanske-karte" value={brojClanske} disabled />

          <label>Ime i prezime:</label>
          <input data-testid="add-iznajmljivanje-imePrezime" value={clan?.imePrezime  || ""} disabled />

          <label>*Inventarski broj:</label>
          <input
            data-testid="add-iznajmljivanje-inventarski-broj"
            value={inventarskiBroj}
            onChange={(e) => setInventarskiBroj(e.target.value.replace(/\D/, ""))}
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
          <button data-testid="add-iznajmljivanje-btn" className="modal-confirm" onClick={handleSubmit} disabled={loading}>
            Sačuvaj
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddIznajmljivanje;
