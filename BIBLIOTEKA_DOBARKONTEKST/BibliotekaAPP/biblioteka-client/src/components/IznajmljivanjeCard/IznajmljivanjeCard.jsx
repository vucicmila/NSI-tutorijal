import { useState, useEffect } from "react";
import { FaEdit, FaTrash, FaCheck } from "react-icons/fa";
import api from "../../api/api";
import EditIznajmljivanje from "../EditIznajmljivanje/EditIznajmljivanje";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import "./IznajmljivanjeCard.css";

function IznajmljivanjeCard({ iznajmljivanje, onRefresh }) {
  const [isEditing, setIsEditing] = useState(false);

  const [rokZaVracanje, setRokZaVracanje] =
    useState(iznajmljivanje.rokZaVracanje);

  const [datumVracanja, setDatumVracanja] =
    useState(iznajmljivanje.datumVracanja);

  const [showEdit, setShowEdit] = useState(false);

  const [showConfirm, setShowConfirm] = useState(false);
  const [error, setError] = useState("");

   useEffect(() => {
    setRokZaVracanje(iznajmljivanje.rokZaVracanje);
    setDatumVracanja(iznajmljivanje.datumVracanja);
  }, [iznajmljivanje]);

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
    const day = String(d.getDate()).padStart(2, "0");
    const month = String(d.getMonth() + 1).padStart(2, "0");
    const year = d.getFullYear();
    const hours = String(d.getHours()).padStart(2, "0");
    const minutes = String(d.getMinutes()).padStart(2, "0");

    return `${day}.${month}.${year}. ${hours}:${minutes}`;
  };


  const formatDateForApi = (dateString) => {
    const d = new Date(dateString);

    const dd = String(d.getDate()).padStart(2, "0");
    const mm = String(d.getMonth() + 1).padStart(2, "0");
    const yyyy = d.getFullYear();
    const hh = String(d.getHours()).padStart(2, "0");
    const min = String(d.getMinutes()).padStart(2, "0");

    return `${dd}.${mm}.${yyyy}. ${hh}:${min}`;
  };

  const handleProduziRok = async () => {
    try {
        const res = await api.put(
        "/Iznajmljivanje/ProduziRokZaVracanje",
        null,
        {
            params: {
            primerakInventarskiBroj: iznajmljivanje.primerak.inventarskiBroj,
            clanBrojClanskeKarte: iznajmljivanje.clan.brojClanskeKarte,
            datumIznajmljivanja: formatDateForApi(
                iznajmljivanje.datumIznajmljivanja
            )
            }
        }
        );

        setRokZaVracanje(res.data.rokZaVracanje);
    } catch (err) {
        alert(err.response?.data || "Greška pri produženju roka");
    }
  };


  const handleVrati = async () => {
    try {
        const res = await api.put(
        "/Iznajmljivanje/VratiIznajmljivanje",
        null,
        {
            params: {
            primerakInventarskiBroj: iznajmljivanje.primerak.inventarskiBroj,
            clanBrojClanskeKarte: iznajmljivanje.clan.brojClanskeKarte,
            datumIznajmljivanja: formatDateForApi(
                iznajmljivanje.datumIznajmljivanja
            )
            }
        }
        );
        onRefresh(); 
    } catch (err) {
        alert(err.response?.data || "Greška pri vraćanju knjige");
    }
  };


  const deleteIznajmljivanje = async () => {
    try {
        await api.delete("/Iznajmljivanje/IzbrisiIznajmljivanje", {
        params: {
            primerakInventarskiBroj: iznajmljivanje.primerak.inventarskiBroj,
            clanBrojClanskeKarte: iznajmljivanje.clan.brojClanskeKarte,
            datumIznajmljivanja: formatDateForApi(
            iznajmljivanje.datumIznajmljivanja
            )
        }
        });

        setShowConfirm(false);
        setError("");
        onRefresh(); 
    } catch (err) {
        const msg =
        err.response?.data?.message ||
        err.response?.data ||
        "Greška pri brisanju iznajmljivanja";

        setError(msg);
        setShowConfirm(false);
    }
  };

  const buildKey = () => {
    const raw = formatDateTime(iznajmljivanje.datumIznajmljivanja);
    const sanitized = raw
      .replace(/\s/g, "_")
      .replace(/\./g, "")
      .replace(/:/g, "");

    return `${iznajmljivanje.clan.brojClanskeKarte}-${iznajmljivanje.primerak.inventarskiBroj}-${sanitized}`;
  };
  const testKey = buildKey();

  return (
    <div className="iznajmljivanjecard-container">
      <div className="iznajmljivanjecard-header">
        <div className="iznajmljivanjecard-actions">
          <button data-testid={`iznajmljivanje-edit-${testKey}`} onClick={() => setShowEdit(true)}>
            <FaEdit />
          </button>
          <button data-testid={`iznajmljivanje-delete-${testKey}`} onClick={() => setShowConfirm(true)}>
            <FaTrash />
          </button>

        </div>
      </div>

      <div className="iznajmljivanjecard-fields">
        <Field testid={`iznajmljivanje-ime-prezime-${testKey}`} label="Ime i prezime člana">
          {iznajmljivanje.clan.imePrezime}
        </Field>

        <Field testid={`iznajmljivanje-broj-clanske-karte-${testKey}`} label="Broj članske karte">
          {iznajmljivanje.clan.brojClanskeKarte}
        </Field>

        <Field testid={`iznajmljivanje-knjiga-naziv-${testKey}`} label="Naslov knjige">
          {iznajmljivanje.primerak.knjigaNaziv}
        </Field>

        <Field testid={`iznajmljivanje-inventarski-broj-${testKey}`} label="Inventarski broj">
          {iznajmljivanje.primerak.inventarskiBroj}
        </Field>
      </div>

      <div className="iznajmljivanjecard-divider" />

      <div className="iznajmljivanjecard-fields">
        <Field testid={`iznajmljivanje-datum-iznajmljivanja-${testKey}`} label="Datum iznajmljivanja">
          {formatDateTime(iznajmljivanje.datumIznajmljivanja)}
        </Field>

        <Field label="Rok za vraćanje">
          <div className="inline-field">
            <span data-testid={`iznajmljivanje-rok-${testKey}`} className="date-value">
                {formatDate(rokZaVracanje)}
            </span>

            {!datumVracanja && (
                <button data-testid={`iznajmljivanje-btn-produzi-${testKey}`} className="renew-btn" onClick={handleProduziRok}>Produži rok</button>
            )}
          </div>

        </Field>

        <Field label="Datum vraćanja">
          <div className="inline-field">
            <span data-testid={`iznajmljivanje-datum-vracanja-${testKey}`} className="date-value">
                {formatDate(datumVracanja)}
            </span>

            {!datumVracanja && (
                <button data-testid={`iznajmljivanje-vrati-${testKey}`} className="renew-btn" onClick={handleVrati}>Vrati iznajmljivanje</button>
            )}
          </div>

        </Field>
      </div>

      {showEdit && (
        <EditIznajmljivanje
            iznajmljivanje={iznajmljivanje}
            onClose={() => setShowEdit(false)}
            onSuccess={onRefresh}
        />
      )}

      {showConfirm && (
        <ConfirmDelete
            message={`Da li ste sigurni da želite da obrišete iznajmljivanje?`}
            onConfirm={deleteIznajmljivanje}
            onCancel={() => setShowConfirm(false)}
        />
      )}

      {error && (
        <div className="iznajmljivanjecard-error">
            <span>{error}</span>
            <button
            className="iznajmljivanjecard-error-close"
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

export default IznajmljivanjeCard;
