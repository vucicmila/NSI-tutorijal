import { useState } from "react";
import { FaTimes } from "react-icons/fa";
import api from "../../api/api";
import { formatDateTime, statusRezervacijeLabel } from "../../helper/Helper";
import "./AddRezervacija.css";

function AddRezervacija({ knjiga, onClose }) {
  const [brojClanskeKarte, setBrojClanskeKarte] = useState("");
  const [telefon, setTelefon] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);
  const [uspeh, setUspeh] = useState(null);

  const handleSubmit = async () => {
    setError("");

    if (!brojClanskeKarte) {
      setError("Unesite broj članske karte!");
      return;
    }

    if (!/^\d{9,10}$/.test(telefon)) {
      setError("Telefon mora imati 9 ili 10 cifara!");
      return;
    }

    try {
      setLoading(true);

      const res = await api.post(
        `/Rezervacija/KreirajRezervaciju/${encodeURIComponent(knjiga.isbn)}`,
        {
          brojClanskeKarte: Number(brojClanskeKarte),
          telefon
        }
      );

      setUspeh(res.data);
    } catch (err) {
      setError(
        err.response?.data?.poruka ||
          err.response?.data ||
          "Greška pri kreiranju rezervacije."
      );
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="rezervacija-overlay" onClick={onClose}>
      <div
        className="rezervacija-modal"
        data-testid="add-rezervacija-modal"
        onClick={(e) => e.stopPropagation()}
      >
        <div className="rezervacija-header">
          <h2>Rezervacija knjige</h2>
          <button className="rezervacija-close" onClick={onClose}>
            <FaTimes />
          </button>
        </div>

        <p className="rezervacija-knjiga">{knjiga?.naziv}</p>

        {!uspeh && (
          <>
            <p className="rezervacija-napomena">
              Knjiga trenutno nema dostupnih primeraka. Rezervacija se kreira uz
              broj članske karte i telefon člana.
            </p>

            <div className="rezervacija-form">
              <label>Broj članske karte:</label>
              <input
                data-testid="add-rezervacija-broj-clanske-karte"
                type="text"
                inputMode="numeric"
                value={brojClanskeKarte}
                onChange={(e) =>
                  setBrojClanskeKarte(e.target.value.replace(/\D/g, ""))
                }
                spellCheck={false}
              />

              <label>Telefon:</label>
              <input
                data-testid="add-rezervacija-telefon"
                type="text"
                inputMode="numeric"
                value={telefon}
                onChange={(e) =>
                  setTelefon(e.target.value.replace(/\D/g, "").slice(0, 10))
                }
                spellCheck={false}
              />
            </div>

            {error && (
              <div className="rezervacija-error">
                <span>{error}</span>
                <button onClick={() => setError("")}>×</button>
              </div>
            )}

            <div className="rezervacija-actions">
              <button
                data-testid="add-rezervacija-btn"
                className="rezervacija-confirm"
                onClick={handleSubmit}
                disabled={loading}
              >
                Rezerviši
              </button>
            </div>
          </>
        )}

        {uspeh && (
          <div className="rezervacija-uspeh" data-testid="add-rezervacija-uspeh">
            <p>Rezervacija je uspešno kreirana.</p>
            <p>
              <strong>Broj rezervacije:</strong> {uspeh.id}
            </p>
            <p>
              <strong>Status:</strong>{" "}
              {statusRezervacijeLabel(uspeh.status)}
            </p>
            <p>
              <strong>Datum rezervacije:</strong>{" "}
              {formatDateTime(uspeh.datumRezervacije)}
            </p>
            <p>
              Biblioteka će vas kontaktirati na telefon {uspeh.telefon} kada
              primerak bude spreman za preuzimanje.
            </p>

            <div className="rezervacija-actions">
              <button className="rezervacija-confirm" onClick={onClose}>
                Zatvori
              </button>
            </div>
          </div>
        )}
      </div>
    </div>
  );
}

export default AddRezervacija;
