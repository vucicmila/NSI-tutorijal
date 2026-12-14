import { useState } from "react";
import { FaEdit, FaCheck, FaTimes, FaTrash } from "react-icons/fa";
import api from "../../api/api";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import "./ClanCard.css";

function ClanCard({ clan, onRefresh }) {
  const [isEditing, setIsEditing] = useState(false);
  const [error, setError] = useState("");
  const [showConfirm, setShowConfirm] = useState(false);

  const [imePrezime, setImePrezime] = useState(clan.imePrezime);
  const [email, setEmail] = useState(clan.email || "");
  const [telefon, setTelefon] = useState(clan.telefon);
  const [adresa, setAdresa] = useState(clan.adresa || "");
  const [datumUclanjenja, setDatumUclanjenja] = useState(clan.datumUclanjenja.slice(0, 10));
  const [clanarinaVaziDo, setClanarinaVaziDo] = useState(clan.clanarinaVaziDo.slice(0, 10));
  const [besplatna, setBesplatna] = useState(clan.besplatnaClanarina);

  const imaIznajmljivanja = Array.isArray(clan.iznajmljivanja);

  const formatDate = (dateString) => {
    const d = new Date(dateString);
    const day = String(d.getDate()).padStart(2, "0");
    const month = String(d.getMonth() + 1).padStart(2, "0");
    const year = d.getFullYear();
    return `${day}.${month}.${year}.`;
  };

  const startEditing = () => {
    setIsEditing(true);
    setError("");
  };

  const cancelEditing = () => {
    setIsEditing(false);
    setError("");

    setImePrezime(clan.imePrezime);
    setEmail(clan.email || "");
    setTelefon(clan.telefon);
    setAdresa(clan.adresa || "");
    setDatumUclanjenja(clan.datumUclanjenja.slice(0, 10));
    setClanarinaVaziDo(clan.clanarinaVaziDo.slice(0, 10));
    setBesplatna(clan.besplatnaClanarina);
  };

  const saveChanges = async () => {
    setError("");

    try {
      const dto = {
        imePrezime: imePrezime == "" ? "" : imePrezime,
        email: email == "" ? "" : email,
        telefon: telefon == "" ? "" : telefon,
        adresa: adresa == "" ? "" : adresa,
        datumUclanjenja: datumUclanjenja == "" ? null : datumUclanjenja,
        clanarinaVaziDo: clanarinaVaziDo == "" ? null : clanarinaVaziDo,
        besplatnaClanarina: besplatna
      };

      await api.put(`/Clan/PromeniClana/${clan.brojClanskeKarte}`, dto);

      setIsEditing(false);
      if (onRefresh) onRefresh();
    } catch (err) {
      setError(err.response?.data || "Greška pri čuvanju izmene");
    }
  };

  const deleteClan = async () => {
    try {
      await api.delete(`/Clan/ObrisiClana/${clan.brojClanskeKarte}`);
      setShowConfirm(false);
      if (onRefresh) onRefresh();
    } catch (err) {
      setError(err.response?.data || "Greška pri brisanju člana");
      setShowConfirm(false);
    }
  };

  const obnoviClanarinu = async () => {
    setError("");

    try {
        const res = await api.put(
        `/Clan/ObnoviClanarinu/${clan.brojClanskeKarte}`
        );

        setClanarinaVaziDo(res.data.clanarinaVaziDo.slice(0, 10));

    } catch (err) {
        setError(err.response?.data || "Greška pri obnovi članarine");
    }
  };

  const closeError = () => {
    setError("");
  };



  return (
    <div className="clancard-container">
      <div className="clancard-header">    
        <h2 data-testid={`clan-h2-${clan.brojClanskeKarte}`}>Članska karta: {clan.brojClanskeKarte}</h2>

        <div className="clancard-actions">
          {!isEditing ? (
            <>
              <button data-testid={`clan-edit-btn-${clan.brojClanskeKarte}`} onClick={startEditing}><FaEdit /></button>
              <button data-testid={`clan-delete-btn-${clan.brojClanskeKarte}`} className="cancel" onClick={() => setShowConfirm(true)}>
                <FaTrash />
              </button>
            </>
          ) : (
            <>
              <button data-testid={`clan-save-btn-${clan.brojClanskeKarte}`} onClick={saveChanges}><FaCheck /></button>
              <button data-testid={`clan-cancel-btn-${clan.brojClanskeKarte}`} className="cancel" onClick={cancelEditing}>
                <FaTimes />
              </button>
            </>
          )}
        </div>
      </div>

      <div className="clancard-fields">
        <Field testid={`clan-imePrezime-${clan.brojClanskeKarte}`} label="Ime i prezime" value={imePrezime} setValue={setImePrezime} isEditing={isEditing} clearError={() => setError("")} />
        <Field testid={`clan-email-${clan.brojClanskeKarte}`} label="Email" value={email} setValue={setEmail} isEditing={isEditing}  />
        <Field testid={`clan-telefon-${clan.brojClanskeKarte}`} label="Telefon" value={telefon} setValue={setTelefon} isEditing={isEditing} />
        <Field testid={`clan-adresa-${clan.brojClanskeKarte}`} label="Adresa" value={adresa} setValue={setAdresa} isEditing={isEditing} />
        <Field testid={`clan-datum-uclanjenja-${clan.brojClanskeKarte}`} label="Datum učlanjenja" type="date" value={isEditing ? datumUclanjenja : formatDate(datumUclanjenja)} setValue={setDatumUclanjenja} isEditing={isEditing} />
        <div className="field">
            <label>Članarina važi do:</label>

            {!isEditing ? (
                <div className="readonly-with-button">
                <span data-testid={`clan-clanarina-${clan.brojClanskeKarte}`} className="readonly-text">{formatDate(clanarinaVaziDo)}</span>
                <button
                    data-testid={`clan-obnovi-btn-${clan.brojClanskeKarte}`}
                    type="button"
                    className="renew-btn"
                    onClick={obnoviClanarinu}
                >
                    Obnovi
                </button>
                </div>
            ) : (
                <input
                type="date"
                value={clanarinaVaziDo}
                onChange={e => setClanarinaVaziDo(e.target.value)}
                />
            )}
            </div>


        <div className="field">
          <label>Besplatna članarina:</label>
          {!isEditing ? (
            <span className="readonly-text">{besplatna}</span>
          ) : (
            <select data-testid={`clan-besplatna-clanarina-${clan.brojClanskeKarte}`} value={besplatna} onChange={e => setBesplatna(e.target.value)}>
              <option value="Da">Da</option>
              <option value="Ne">Ne</option>
            </select>
          )}
        </div>
      </div>

      {error && (
        <div className="clancard-error">
            <span>{error}</span>
            <button className="clancard-error-close" onClick={closeError}>
            ×
            </button>
        </div>
      )}

      {showConfirm && (
        <ConfirmDelete
          message={`Da li ste sigurni da želite da obrišete člana #${clan.brojClanskeKarte}?`}
          onConfirm={deleteClan}
          onCancel={() => setShowConfirm(false)}
        />
      )}


     {imaIznajmljivanja && (
        <div className="clancard-iznajmljivanja">
            <h4>Iznajmljivanja:</h4>

            {clan.iznajmljivanja.length === 0 ? (
            <p className="no-iznajmljivanja">Nema iznajmljivanja.</p>
            ) : (
            <>
                <div className="iznajmljivanje-header">
                <span className="datum">Datum iznajmljivanja</span>
                <span className="knjiga">Naslov knjige</span>
                <span className="vraceno">Vraćeno</span>
                </div>

                <ul>
                {clan.iznajmljivanja.map(i => (
                    <li key={i.id} className="iznajmljivanje-row">
                    <span className="datum">{formatDate(i.datumIznajmljivanja)}</span>
                    <span className="knjiga">{i.primerak?.naziv || "Nepoznata knjiga"}</span>
                    <span className="vraceno">
                        <input
                        type="checkbox"
                        checked={i.datumVracanja !== null}
                        readOnly
                        />
                    </span>
                    </li>
                ))}
                </ul>
            </>
            )}
        </div>
        )}


    </div>


  );
}

function Field({ testid, label, value, setValue, isEditing, type = "text", clearError }) {
  return (
    <div className="field">
      <label>{label}:</label>
      {!isEditing ? (
        <span className="readonly-text">{value || "/"}</span>
      ) : (
        <input
          data-testid={testid}
          type={type}
          value={value || ""}
          spellCheck={false}
          onChange={e => {
            setValue(e.target.value);
            clearError?.();
          
          }}
        />
      )}
    </div>
  );
}


export default ClanCard;
