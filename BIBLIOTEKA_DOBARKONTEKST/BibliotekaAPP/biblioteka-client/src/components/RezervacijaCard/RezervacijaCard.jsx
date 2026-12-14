import { useState } from "react";
import { FaCheck, FaInfoCircle } from "react-icons/fa";
import api from "../../api/api";
import {
  formatDateTime,
  statusRezervacijeLabel
} from "../../helper/Helper";
import RezervacijaInfo from "../RezervacijaInfo/RezervacijaInfo";
import "./RezervacijaCard.css";

function RezervacijaCard({ rezervacija, onRefresh }) {
  const [showInfo, setShowInfo] = useState(false);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState("");

  const mozeRealizacija =
    rezervacija.status === "SpremnaZaPreuzimanje" &&
    (!rezervacija.rokZaPreuzimanje ||
      new Date(rezervacija.rokZaPreuzimanje) > new Date());

  const handleRealizuj = async () => {
    setError("");
    setLoading(true);

    try {
      await api.post(`/Rezervacija/RealizujRezervaciju/${rezervacija.id}`);
      onRefresh?.();
    } catch (err) {
      setError(
        err.response?.data?.poruka ||
          err.response?.data ||
          "Greška pri realizaciji rezervacije."
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div
      className="rezervacijacard-container"
      data-testid={`rezervacija-card-${rezervacija.id}`}
    >
      <div className="rezervacijacard-header">
        <span
          className={`rezervacija-status rezervacija-status-${rezervacija.status}`}
        >
          {statusRezervacijeLabel(rezervacija.status)}
        </span>

        <div className="rezervacijacard-actions">
          <button
            title="Detalji"
            onClick={() => setShowInfo(true)}
          >
            <FaInfoCircle />
          </button>

          {mozeRealizacija && (
            <button
              data-testid={`rezervacija-realizuj-${rezervacija.id}`}
              title="Realizuj rezervaciju"
              onClick={handleRealizuj}
              disabled={loading}
            >
              <FaCheck />
            </button>
          )}
        </div>
      </div>

      <div className="rezervacijacard-fields">
        <Field label="Broj rezervacije">{rezervacija.id}</Field>
        <Field label="Knjiga">{rezervacija.nazivKnjige}</Field>
        <Field label="ISBN">{rezervacija.knjigaIsbn}</Field>
        <Field label="Član">
          {rezervacija.imePrezimeClana} ({rezervacija.brojClanskeKarte})
        </Field>
        <Field label="Telefon">{rezervacija.telefon}</Field>
      </div>

      <div className="rezervacijacard-divider" />

      <div className="rezervacijacard-fields">
        <Field label="Datum rezervacije">
          {formatDateTime(rezervacija.datumRezervacije)}
        </Field>
        <Field label="Primerak">
          {rezervacija.primerakInventarskiBroj}
        </Field>
        <Field label="Rok za preuzimanje">
          {formatDateTime(rezervacija.rokZaPreuzimanje)}
        </Field>
        <Field label="Datum realizacije">
          {formatDateTime(rezervacija.datumRealizacije)}
        </Field>
        <Field label="Datum isteka">
          {formatDateTime(rezervacija.datumIsteka)}
        </Field>
      </div>

      {error && (
        <div className="rezervacijacard-error">
          <span>{error}</span>
          <button onClick={() => setError("")}>×</button>
        </div>
      )}

      {showInfo && (
        <RezervacijaInfo
          id={rezervacija.id}
          onClose={() => setShowInfo(false)}
        />
      )}
    </div>
  );
}

function Field({ label, children }) {
  return (
    <div className="field">
      <label>{label}:</label>
      <span>{children || "/"}</span>
    </div>
  );
}

export default RezervacijaCard;
