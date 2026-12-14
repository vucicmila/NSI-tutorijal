import { useState, useEffect } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import "./AddPrimerak.css";

function AddPrimerak({ onClose, onSuccess }) {
  const [inventarskiBroj, setInventarskiBroj] = useState("");
  const [status, setStatus] = useState(0); 
  const [datumNabavke, setDatumNabavke] = useState("");
  const [isbn, setIsbn] = useState("");

  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    const fetchInventarski = async () => {
      try {
        const res = await api.get("/Primerak/NajveciInventarskiBroj");
        setInventarskiBroj(String(res.data + 1));
      } catch {
        setError("Greška pri preuzimanju inventarskog broja.");
      }
    };
    fetchInventarski();
  }, []);

  const handleSubmit = async () => {
    setError("");
    try {
      setLoading(true);

      await api.post("/Primerak/DodajPrimerak", {
        InventarskiBroj: inventarskiBroj,
        DatumNabavke: datumNabavke ? new Date(datumNabavke).toISOString() : null,
        URestauraciji: status === 2,
        KnjigaISBN: isbn
      });

      setLoading(false);
      onSuccess?.();  
      onClose();      
    } catch (err) {
        setLoading(false);

        let msg = "Greška pri dodavanju primerka.";

        if (err.response?.data) {
            const data = err.response.data;

            if (typeof data === "string") {
              msg = data; 
            } 
            else if (data.errors) {
              const firstKey = Object.keys(data.errors)[0];
              msg = data.errors[firstKey][0];
            } 
            else if (data.title) {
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
          <h2>Dodavanje primerka</h2>
          <button className="modal-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="modal-form">
          <label>*Inventarski broj:</label>
          <input data-testid="add-primerak-inventarskiBroj" value={inventarskiBroj} disabled />

          <label>*Status:</label>
          <select data-testid="add-primerak-status" value={status} onChange={e => setStatus(Number(e.target.value))}>
            <option value={0}>Dostupno</option>
            <option value={2}>Restauracija</option>
          </select>

          <label>*Datum nabavke:</label>
          <input
            data-testid="add-primerak-datumNabavke"
            type="date"
            value={datumNabavke}
            onChange={e => setDatumNabavke(e.target.value)}
          />

          <label>*ISBN knjige:</label>
          <input
            data-testid="add-primerak-isbn"
            value={isbn}
            onChange={e => setIsbn(e.target.value)}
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
          <button data-testid="add-primerak-save-btn" className="modal-confirm" onClick={handleSubmit} disabled={loading}>
            Sačuvaj
          </button>
        </div>
      </div>
    </div>
  );
}

export default AddPrimerak;
