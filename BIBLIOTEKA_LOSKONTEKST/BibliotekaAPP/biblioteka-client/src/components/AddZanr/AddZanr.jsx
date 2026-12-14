import { useState, useRef, useEffect } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import "./AddZanr.css";

function AddZanr({ onClose, onSuccess }) {
  const [naziv, setNaziv] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  const inputRef = useRef(null);

  useEffect(() => {
    if (inputRef.current) {
      inputRef.current.focus();
    }
  }, []);

  const handleSubmit = async () => {
    setError("");

    try {
      setLoading(true);

      await api.post("/Zanr/DodajZanr", {
        Naziv: naziv 
      });

      setLoading(false);
      onSuccess?.();
      onClose();
    } catch (err) {
      setLoading(false);

      let msg = "Greška pri dodavanju žanra.";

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
    <div className="imageformat-overlay" onClick={onClose}>
      <div data-testid="add-zanr-modal" className="imageformat" onClick={e => e.stopPropagation()}>
        <div className="addzanr-header">
          <h2>Dodavanje žanra</h2>
          <button data-testid="add-zanr-close" className="addzanr-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <div className="addzanr-form">
          <label>*Naziv:</label>
          <input
            data-testid="add-zanr-input"
            ref={inputRef}
            type="text"
            value={naziv}
            onChange={e => setNaziv(e.target.value)}
            spellCheck={false}
          />
        </div>

        {error && (
          <div className="addzanr-error">
            <span>{error}</span>
            <button onClick={() => setError("")}>×</button>
          </div>
        )}

        <div className="addzanr-actions">
          <button
            data-testid="add-zanr-save"
            className="addzanr-confirm"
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

export default AddZanr;
