import { useState, useEffect } from "react";
import { FaEdit, FaCheck, FaTimes, FaTrash } from "react-icons/fa";
import api from "../../api/api";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import "./PrimerakCard.css";

const STATUS_LABEL = {
  0: "Dostupno",
  1: "Iznajmljeno",
  2: "Restauracija",
  3: "Rezervisano"
};

const STATUS_CLASS = {
  0: "status-dostupno",
  1: "status-iznajmljeno",
  2: "status-restauracija",
  3: "status-rezervisano"
};

function PrimerakCard({ primerak, onRefresh }) {
  const [isEditing, setIsEditing] = useState(false);
  const [showConfirm, setShowConfirm] = useState(false);
  const [error, setError] = useState("");

  const [datumNabavke, setDatumNabavke] = useState(primerak.datumNabavke);
  const [status, setStatus] = useState(primerak.status);
  const [isbn, setIsbn] = useState(primerak.knjiga?.isbn || "");
  const [knjigaInfo, setKnjigaInfo] = useState(primerak.knjiga || null);

  const formatDate = (dateString) => {
    const d = new Date(dateString);
    const day = String(d.getDate()).padStart(2, "0");
    const month = String(d.getMonth() + 1).padStart(2, "0");
    const year = d.getFullYear();
    return `${day}.${month}.${year}.`;
  };

  useEffect(() => {
    setStatus(primerak.status);
    setDatumNabavke(primerak.datumNabavke);
    setIsbn(primerak.knjiga?.isbn || "");
    setKnjigaInfo(primerak.knjiga || null);
  }, [primerak]);

  const cancelEditing = () => {
    setIsEditing(false);
    setDatumNabavke(primerak.datumNabavke);
    setStatus(primerak.status);
    setIsbn(primerak.knjiga?.isbn || "");
    setKnjigaInfo(primerak.knjiga || null);
    setError("");
  };

  const saveChanges = async () => {
    try {
        const dto = {
          datumNabavke: datumNabavke ? new Date(datumNabavke).toISOString() : null,
          uRestauraciji: Number(status) === 2,
          knjigaISBN: isbn
        };

        await api.put(
          `/Primerak/PromeniPrimerak/${primerak.inventarskiBroj}`,
          dto
        );
        const response = await api.get(`/Primerak/PreuzmiPrimerak/${primerak.inventarskiBroj}`);
        const updatedPrimerak = response.data;

        setKnjigaInfo(updatedPrimerak.knjiga || null);
        setDatumNabavke(updatedPrimerak.datumNabavke);
        setStatus(updatedPrimerak.status);
        setIsbn(updatedPrimerak.knjiga?.isbn || "");
        setIsEditing(false);
        setError("");
    } catch (err) {
      const msg =
        err.response?.data?.message ||
        err.response?.data ||
        "Greška pri izmeni primerka";
        setError(msg);
    }
  };


  const deletePrimerak = async () => {
    try {
      await api.delete(`/Primerak/IzbrisiPrimerak/${primerak.inventarskiBroj}`);
      setShowConfirm(false);

      if (onRefresh) onRefresh();  
    } catch (err) {
      setError(err.response?.data || "Greška pri brisanju primerka");
      setShowConfirm(false);
    }
  };


  return (
    <div className="primerakcard-container">
      <div className="primerakcard-header">
        <h2 className="primerakcard-title">Inventarski broj: {primerak.inventarskiBroj}</h2>
        <div className="primerakcard-actions">
          {!isEditing ? (
            <>
              {Number(status) !== 3 && (
                <button data-testid={`primerak-edit-btn-${primerak.inventarskiBroj}`} className="primerakcard-btn" onClick={() => setIsEditing(true)}>
                  <FaEdit />
                </button>
              )}
              {Number(status) !== 3 && (
                <button
                  data-testid={`primerak-delete-btn-${primerak.inventarskiBroj}`}
                  className="primerakcard-btn cancel"
                  onClick={() => setShowConfirm(true)}
                >
                  <FaTrash />
                </button>
              )}
            </>
          ) : (
            <>
              <button data-testid={`primerak-save-btn-${primerak.inventarskiBroj}`} className="primerakcard-btn" onClick={saveChanges}>
                <FaCheck />
              </button>
              <button className="primerakcard-btn cancel" onClick={cancelEditing}>
                <FaTimes />
              </button>
            </>
          )}
        </div>
      </div>

      <div className="primerakcard-fields">
        <Field
          label="Status"
          isEditing={isEditing}
          value={STATUS_LABEL[status]}
          statusClass={STATUS_CLASS[status]}
        >
          {isEditing ? (
            primerak.status == 1 ? (
              <span className={`status ${STATUS_CLASS[status]}`}>
                {STATUS_LABEL[status]}
              </span>
            ) : (
              <select data-testid={`primerak-status-${primerak.inventarskiBroj}`} value={status} onChange={e => setStatus(Number(e.target.value))}>
                {[0, 2].map(s => (
                  <option key={s} value={s}>
                    {STATUS_LABEL[s]}
                  </option>
                ))}
              </select>
            )
          ) : null}
        </Field>

        <Field label="Datum nabavke" isEditing={isEditing} value={formatDate(datumNabavke)}>
          <input
            type="date"
            data-testid={`primerak-datum-${primerak.inventarskiBroj}`}
            value={datumNabavke?.slice(0, 10)}
            onChange={e => setDatumNabavke(e.target.value)}
          />
        </Field>
      </div>

      {knjigaInfo && (
        <>
          <div className="primerakcard-divider" />
          <div className="primerakcard-fields">
            <Field label="ISBN" value={knjigaInfo.isbn} isEditing={isEditing}>
              {isEditing ? (
                <input data-testid={`primerak-isbn-${primerak.inventarskiBroj}`} value={isbn} onChange={e => setIsbn(e.target.value)} />
              ) : (
                knjigaInfo.isbn
              )}
            </Field>

            {!isEditing && (
              <>
                <Field label="Naziv knjige" value={knjigaInfo.naziv || "/"} />
                <Field label="Autor" value={knjigaInfo.autor || "/"} />
                <Field label="Žanr" value={knjigaInfo.zanr || "/"} />
              </>
            )}
          </div>
        </>
      )}

      {showConfirm && (
        <ConfirmDelete
          message={`Da li ste sigurni da želite da obrišete primerak #${primerak.inventarskiBroj}?`}
          onConfirm={deletePrimerak}
          onCancel={() => setShowConfirm(false)}
        />
      )}

      {error && (
        <div className="primerakcard-error">
            <span>{error}</span>
            <button
            className="primerakcard-error-close"
            onClick={() => setError("")}
            >
            ×
            </button>
        </div>
      )}

    </div>
  );
}

function Field({ label, value, isEditing, children, statusClass }) {
  return (
    <div className="field">
      <label>{label}:</label>
      {!isEditing ? (
        <span className={`status ${statusClass || ""}`} spellCheck = {false} >{value || "/"} </span>
      ) : (
        children
      )}
    </div>
  );
}

export default PrimerakCard;
