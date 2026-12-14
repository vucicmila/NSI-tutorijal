import { useState, useRef, useEffect } from "react";
import { FaTrash, FaEdit, FaCheck, FaTimes } from "react-icons/fa";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import api from "../../api/api";
import "./AutorCard.css";

function AutorCard({ autor, onRefresh }) {
  const [error, setError] = useState("");
  const [showConfirm, setShowConfirm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);

  const [imePrezime, setImePrezime] = useState(autor.imePrezime);
  const [datumRodjenja, setDatumRodjenja] = useState(autor.datumRodjenja);
  const [datumSmrti, setDatumSmrti] = useState(autor.datumSmrti);
  const [drzavaRodjenja, setDrzavaRodjenja] = useState(autor.drzavaRodjenja);
  const [mestoRodjenja, setMestoRodjenja] = useState(autor.mestoRodjenja || "");
  const [biografija, setBiografija] = useState(autor.biografija || "");

  const extractErrorMessage = (err, fallback) => {
    if (err.response?.data) {
      const data = err.response.data;

      if (typeof data === "string") {
        return data; 
      }

      if (data.errors) {
        const firstKey = Object.keys(data.errors)[0];
        return data.errors[firstKey][0];
      }

      if (data.title) {
        return data.title;
      }
    }

    return fallback;
  };

  const formatDate = (dateString) => {
    if (!dateString) return "";
    const d = new Date(dateString);
    return `${String(d.getDate()).padStart(2, "0")}.${String(d.getMonth() + 1).padStart(2, "0")}.${d.getFullYear()}.`;
  };

  const startEditing = () => {
    setIsEditing(true);
    setError("");
  };

  const cancelEditing = () => {
    setIsEditing(false);
    setError("");

    setImePrezime(autor.imePrezime);
    setDatumRodjenja(autor.datumRodjenja);
    setDatumSmrti(autor.datumSmrti);
    setDrzavaRodjenja(autor.drzavaRodjenja);
    setMestoRodjenja(autor.mestoRodjenja || "");
    setBiografija(autor.biografija || "");
  };

  const saveChanges = async () => {
    try {
      const dto = {
        ImePrezime: imePrezime?.trim() || null,
        DrzavaRodjenja: drzavaRodjenja?.trim() || null,
        MestoRodjenja: mestoRodjenja?.trim() || null,
        Biografija: biografija?.trim() || null,
        DatumRodjenja: datumRodjenja
          ? new Date(datumRodjenja).toISOString()
          : null,
        DatumSmrti: datumSmrti
          ? new Date(datumSmrti).toISOString()
          : null
      };

      await api.put(
        `/Autor/PromeniAutora/${encodeURIComponent(autor.imePrezime)}`,
        dto
      );

      setIsEditing(false);
      setError("");
      if (onRefresh) onRefresh();
    } catch (err) {
      setError(extractErrorMessage(err, "Greška pri izmeni autora"));
    }
  };

  const deleteAutor = async () => {
    try {
      await api.delete(
        `/Autor/IzbrisiAutora/${encodeURIComponent(autor.imePrezime)}`
      );

      setShowConfirm(false);
      if (onRefresh) onRefresh();
    } catch (err) {
      setError(extractErrorMessage(err, "Greška pri brisanju autora"));
      setShowConfirm(false);
    }

  };

  const bioRef = useRef(null);

  useEffect(() => {
    const ta = bioRef.current;
    if (!ta) return;

    ta.style.height = "auto";
    ta.style.height = ta.scrollHeight + "px";
    }, [biografija, isEditing]);

  const closeError = () => {
    setError(""); 
  };

  return (
    <div className="autorcard-container">
      <div className="autorcard-header">
        <input
          data-testid={`autor-card-ime-${autor.imePrezime}`}
          className={`autorcard-title ${isEditing ? "editing" : ""}`}
          value={imePrezime}
          readOnly={!isEditing}
          onChange={(e) => setImePrezime(e.target.value)}
          spellCheck={false}
        />

        <div className="autorcard-actions">
          {!isEditing ? (
            <>
              <button data-testid={`autor-edit-${autor.imePrezime}`} className="autorcard-btn edit" onClick={startEditing}>
                <FaEdit />
              </button>
              <button data-testid={`autor-delete-${autor.imePrezime}`} className="autorcard-btn delete" onClick={() => setShowConfirm(true)}>
                <FaTrash />
              </button>
            </>
          ) : (
            <>
              <button data-testid={`autor-save-${autor.imePrezime}`} className="autorcard-btn save" onClick={saveChanges}>
                <FaCheck />
              </button>
              <button data-testid={`autor-cancel-${autor.imePrezime}`} className="autorcard-btn cancel" onClick={cancelEditing}>
                <FaTimes />
              </button>
            </>
          )}
        </div>
      </div>

      <div className="autorcard-details">
        <div className="field">
          <label>Datum rođenja:</label>
          {!isEditing ? (
            <span className="readonly-text">{formatDate(datumRodjenja)}</span>
          ) : (
            <input type="date" value={datumRodjenja?.slice(0, 10)} onChange={e => setDatumRodjenja(e.target.value)} spellCheck={false}/>
          )}
        </div>

        <div className="field">
            <label>Datum smrti:</label>
            {!isEditing ? (
                <span className="readonly-text">{datumSmrti ? formatDate(datumSmrti) : "/"}</span>
            ) : (
                <input
                type="date"
                value={datumSmrti?.slice(0, 10) || ""}
                onChange={e => setDatumSmrti(e.target.value)}
                spellCheck={false}
                />
            )}
        </div>


        <div className="field">
          <label>Država rođenja:</label>
          <input readOnly={!isEditing} value={drzavaRodjenja} onChange={e => setDrzavaRodjenja(e.target.value)} spellCheck={false}/>
        </div>

        <div className="field">
          <label>Mesto rođenja:</label>
          <input readOnly={!isEditing} value={mestoRodjenja || "/"} onChange={e => setMestoRodjenja(e.target.value)} spellCheck={false}/>
        </div>

        <div className="field biografija">
          <label>Biografija:</label>
          {!isEditing ? (
            <span className="readonly-text">{biografija || "/"}</span>
          ) : (
            <textarea
                ref={bioRef}
                value={biografija}
                onChange={e => setBiografija(e.target.value)}
                rows={1}
                spellCheck={false}
                />
          )}
        </div>
      </div>

      {error && (
        <div className="bibliotekarcard-error">
          <span>{error}</span>
          <button
            className="bibliotekarcard-error-close"
            onClick={() => setError("")}
          >
            ×
          </button>
        </div>
      )}

      {showConfirm && (
        <ConfirmDelete
          message={`Da li ste sigurni da želite da obrišete autora "${autor.imePrezime}"?`}
          onConfirm={deleteAutor}
          onCancel={() => setShowConfirm(false)}
        />
      )}
    </div>
  );
}

export default AutorCard;
