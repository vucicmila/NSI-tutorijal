import { useState } from "react";
import { FaCheck, FaTimes, FaTrash } from "react-icons/fa";
import api from "../../api/api";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import "./RezervacijaCard.css";

const STATUS_CLASS = {
  Aktivna: "rezervacija-status-aktivna",
  Spremna: "rezervacija-status-spremna",
  Realizovana: "rezervacija-status-realizovana",
  Otkazana: "rezervacija-status-otkazana",
  Istekla: "rezervacija-status-istekla"
};

function RezervacijaCard({ rezervacija, onRefresh }) {
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [showCancelConfirm, setShowCancelConfirm] = useState(false);
  const [showDeleteConfirm, setShowDeleteConfirm] = useState(false);

  const jeAktivna =
    rezervacija.status === "Aktivna" || rezervacija.status === "Spremna";

  const formatDate = (dateString) => {
    if (!dateString) return "/";
    const d = new Date(dateString);
    return `${String(d.getDate()).padStart(2, "0")}.${String(
      d.getMonth() + 1
    ).padStart(2, "0")}.${d.getFullYear()}.`;
  };

  const formatDateTime = (dateString) => {
    if (!dateString) return "/";
    const d = new Date(dateString);
    return `${formatDate(dateString)} ${String(d.getHours()).padStart(2, "0")}:${String(
      d.getMinutes()
    ).padStart(2, "0")}`;
  };

  const handleRealizuj = async () => {
    setError("");
    try {
      setLoading(true);
      await api.put(`/Rezervacija/RealizujRezervaciju/${rezervacija.id}`);
      setLoading(false);
      onRefresh?.();
    } catch (err) {
      setLoading(false);
      setError(err.response?.data || "Greška pri realizaciji rezervacije.");
    }
  };

  const handleOtkazi = async () => {
    setError("");
    try {
      setLoading(true);
      await api.put(`/Rezervacija/OtkaziRezervaciju/${rezervacija.id}`);
      setLoading(false);
      setShowCancelConfirm(false);
      onRefresh?.();
    } catch (err) {
      setLoading(false);
      setShowCancelConfirm(false);
      setError(err.response?.data || "Greška pri otkazivanju rezervacije.");
    }
  };

  const handleObrisi = async () => {
    setError("");
    try {
      setLoading(true);
      await api.delete(`/Rezervacija/IzbrisiRezervaciju/${rezervacija.id}`);
      setLoading(false);
      setShowDeleteConfirm(false);
      onRefresh?.();
    } catch (err) {
      setLoading(false);
      setShowDeleteConfirm(false);
      setError(err.response?.data || "Greška pri brisanju rezervacije.");
    }
  };

  return (
    <div
      className="rezervacijacard-container"
      data-testid={`rezervacija-card-${rezervacija.id}`}
    >
      <div className="rezervacijacard-header">
        <span
          className={`rezervacija-status ${STATUS_CLASS[rezervacija.status] || ""}`}
          data-testid={`rezervacija-status-${rezervacija.id}`}
        >
          {rezervacija.status}
        </span>

        <div className="rezervacijacard-actions">
          {rezervacija.status === "Spremna" && (
            <button
              data-testid={`rezervacija-realizuj-${rezervacija.id}`}
              title="Realizuj rezervaciju"
              onClick={handleRealizuj}
              disabled={loading}
            >
              <FaCheck />
            </button>
          )}

          {jeAktivna && (
            <button
              data-testid={`rezervacija-otkazi-${rezervacija.id}`}
              title="Otkaži rezervaciju"
              onClick={() => setShowCancelConfirm(true)}
              disabled={loading}
            >
              <FaTimes />
            </button>
          )}

          {!jeAktivna && (
            <button
              data-testid={`rezervacija-obrisi-${rezervacija.id}`}
              title="Obriši rezervaciju"
              onClick={() => setShowDeleteConfirm(true)}
              disabled={loading}
            >
              <FaTrash />
            </button>
          )}
        </div>
      </div>

      <div className="rezervacijacard-fields">
        <Field
          testid={`rezervacija-ime-prezime-${rezervacija.id}`}
          label="Ime i prezime člana"
        >
          {rezervacija.clan?.imePrezime}
        </Field>

        <Field
          testid={`rezervacija-broj-clanske-karte-${rezervacija.id}`}
          label="Broj članske karte"
        >
          {rezervacija.clan?.brojClanskeKarte}
        </Field>

        <Field
          testid={`rezervacija-knjiga-naziv-${rezervacija.id}`}
          label="Naslov knjige"
        >
          {rezervacija.knjiga?.naziv}
        </Field>

        <Field
          testid={`rezervacija-knjiga-isbn-${rezervacija.id}`}
          label="ISBN"
        >
          {rezervacija.knjiga?.isbn}
        </Field>

        <Field label="Autor">
          {rezervacija.knjiga?.autor}
        </Field>
      </div>

      <div className="rezervacijacard-divider" />

      <div className="rezervacijacard-fields">
        <Field
          testid={`rezervacija-datum-${rezervacija.id}`}
          label="Datum rezervacije"
        >
          {formatDateTime(rezervacija.datumRezervacije)}
        </Field>

        <Field label="Pozicija na listi čekanja">
          {rezervacija.pozicijaNaListi != null
            ? `${rezervacija.pozicijaNaListi}.`
            : "/"}
        </Field>

        <Field label="Rok za preuzimanje">
          {formatDateTime(rezervacija.rokZaPreuzimanje)}
        </Field>

        <Field label="Dodeljeni primerak">
          {rezervacija.primerak?.inventarskiBroj || "/"}
        </Field>

        {rezervacija.datumRealizacije && (
          <Field label="Datum realizacije">
            {formatDateTime(rezervacija.datumRealizacije)}
          </Field>
        )}

        {rezervacija.datumOtkazivanja && (
          <Field label="Datum otkazivanja">
            {formatDateTime(rezervacija.datumOtkazivanja)}
          </Field>
        )}
      </div>

      {showCancelConfirm && (
        <ConfirmDelete
          message="Da li ste sigurni da želite da otkažete rezervaciju?"
          onConfirm={handleOtkazi}
          onCancel={() => setShowCancelConfirm(false)}
        />
      )}

      {showDeleteConfirm && (
        <ConfirmDelete
          message="Da li ste sigurni da želite da obrišete rezervaciju?"
          onConfirm={handleObrisi}
          onCancel={() => setShowDeleteConfirm(false)}
        />
      )}

      {error && (
        <div className="rezervacijacard-error">
          <span>{error}</span>
          <button
            className="rezervacijacard-error-close"
            onClick={() => setError("")}
          >
            ×
          </button>
        </div>
      )}
    </div>
  );
}

function Field({ testid, label, children }) {
  return (
    <div className="field">
      <label>{label}:</label>
      <span data-testid={testid}> {children || "/"} </span>
    </div>
  );
}

export default RezervacijaCard;
