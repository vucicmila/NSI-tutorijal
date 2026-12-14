import { useState, useRef, useEffect } from "react";
import { FaEdit, FaTrash, FaCheck, FaTimes } from "react-icons/fa";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import api from "../../api/api";
import "./ZanrCard.css";

function ZanrCard({ zanr, onRefresh }) {
  const [isEditing, setIsEditing] = useState(false);
  const [naziv, setNaziv] = useState(zanr.naziv);
  const [error, setError] = useState("");
  const [showConfirm, setShowConfirm] = useState(false);

  const inputRef = useRef(null);

  useEffect(() => {
    if (isEditing && inputRef.current) {
      inputRef.current.focus();
      const length = inputRef.current.value.length;
      inputRef.current.setSelectionRange(length, length);
    }
  }, [isEditing]);

  const startEditing = () => {
    setIsEditing(true);
    setError("");
  };

  const cancelEditing = () => {
    setIsEditing(false);
    setNaziv(zanr.naziv); 
    setError("");
  };

  const saveChanges = async () => {
    setError("");
    try {
      const res = await api.put("/Zanr/PromeniZanr", {
        StariNaziv: zanr.naziv,
        NoviNaziv: naziv
      });

      setIsEditing(false);
      setError("");
      if (onRefresh) onRefresh();
    } catch (err) {
      let msg = "Greška pri čuvanju promena.";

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

  const deleteZanr = async () => {
    try {
      await api.delete(`/Zanr/IzbrisiZanr/${encodeURIComponent(zanr.naziv)}`);
      setError("");
      setShowConfirm(false);
      if (onRefresh) onRefresh();
    } catch (err) {
      setShowConfirm(false);
      if (err.response && err.response.data) {
        setError(err.response.data);
      } else {
        setError("Greška pri brisanju žanra");
      }
    }
  };

  const confirmAndDelete = () => {
    setError("");
    setShowConfirm(true);
  };

  return (
    <div data-testid="zanrcard-container" className="zanrcard-container">
      <input
        data-testid={`zanr-card-input-${zanr.naziv}`}
        ref={inputRef}
        className={`zanrcard-naziv ${isEditing ? "editing" : ""}`}
        type="text"
        value={naziv}
        readOnly={!isEditing}
        onChange={(e) => setNaziv(e.target.value)}
        spellCheck={false}
      />

      <div className="zanrcard-actions">
        {!isEditing && (
          <>
            <button data-testid={`zanr-edit-${zanr.naziv}`} className="zanrcard-btn edit" onClick={startEditing} title="Izmeni">
              <FaEdit />
            </button>
            <button data-testid={`zanr-delete-${zanr.naziv}`} className="zanrcard-btn delete" onClick={confirmAndDelete} title="Obriši">
              <FaTrash />
            </button>
          </>
        )}

        {isEditing && (
          <>
            <button data-testid={`zanr-save-${zanr.naziv}`} className="zanrcard-btn save" onClick={saveChanges} title="Sačuvaj">
              <FaCheck />
            </button>
            <button data-testid={`zanr-cancel-${zanr.naziv}`} className="zanrcard-btn cancel" onClick={cancelEditing} title="Otkaži">
              <FaTimes />
            </button>
          </>
        )}
      </div>

      {error && (
        <div className="zanrcard-error">
          <span>{error}</span>
          <button
            className="zanrcard-error-close"
            onClick={() => setError("")}
            title="Zatvori"
          >
            ×
          </button>
        </div>
      )}

      {showConfirm && (
        <ConfirmDelete
          message={`Da li ste sigurni da želite da obrišete žanr "${naziv}"?`}
          onConfirm={deleteZanr}
          onCancel={() => setShowConfirm(false)}
        />
      )}
    </div>
  );
}

export default ZanrCard;
