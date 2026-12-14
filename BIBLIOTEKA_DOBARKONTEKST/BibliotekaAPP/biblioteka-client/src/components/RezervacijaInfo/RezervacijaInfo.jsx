import { useEffect, useState } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import {
  formatDateTime,
  statusRezervacijeLabel
} from "../../helper/Helper";
import "./RezervacijaInfo.css";

function RezervacijaInfo({ id, onClose }) {
  const [rezervacija, setRezervacija] = useState(null);
  const [error, setError] = useState("");

  useEffect(() => {
    const ucitaj = async () => {
      try {
        const res = await api.get(`/Rezervacija/PreuzmiRezervaciju/${id}`);
        setRezervacija(res.data);
      } catch (err) {
        setError(
          err.response?.data?.poruka ||
            err.response?.data ||
            "Greška pri učitavanju rezervacije."
        );
      }
    };

    ucitaj();
  }, [id]);

  return (
    <div className="rezervacija-info-overlay" onClick={onClose}>
      <div
        className="rezervacija-info"
        data-testid="rezervacija-info-modal"
        onClick={(e) => e.stopPropagation()}
      >
        <button className="rezervacija-info-close" onClick={onClose}>
          <FaTimes />
        </button>

        <h2>Detalji rezervacije</h2>

        {error && <p className="rezervacija-info-error">{error}</p>}

        {!rezervacija && !error && <p>Učitavanje...</p>}

        {rezervacija && (
          <div className="rezervacija-info-fields">
            <Info label="Broj rezervacije" value={rezervacija.id} />
            <Info label="Član" value={rezervacija.imePrezimeClana} />
            <Info label="Broj članske karte" value={rezervacija.brojClanskeKarte} />
            <Info label="Telefon" value={rezervacija.telefon} />
            <Info label="Knjiga" value={rezervacija.nazivKnjige} />
            <Info label="ISBN" value={rezervacija.knjigaIsbn} />
            <Info
              label="Status"
              value={statusRezervacijeLabel(rezervacija.status)}
            />
            <Info
              label="Datum rezervacije"
              value={formatDateTime(rezervacija.datumRezervacije)}
            />
            <Info
              label="Primerak"
              value={rezervacija.primerakInventarskiBroj}
            />
            <Info
              label="Datum spremnosti"
              value={formatDateTime(rezervacija.datumSpremnosti)}
            />
            <Info
              label="Rok za preuzimanje"
              value={formatDateTime(rezervacija.rokZaPreuzimanje)}
            />
            <Info
              label="Datum realizacije"
              value={formatDateTime(rezervacija.datumRealizacije)}
            />
            <Info
              label="Datum isteka"
              value={formatDateTime(rezervacija.datumIsteka)}
            />
          </div>
        )}
      </div>
    </div>
  );
}

function Info({ label, value }) {
  return (
    <div className="rezervacija-info-field">
      <span className="rezervacija-info-label">{label}:</span>
      <span>{value ?? "/"}</span>
    </div>
  );
}

export default RezervacijaInfo;
