import { useState, useEffect } from "react";
import { FaTrash, FaEdit, FaCheck, FaTimes, FaEyeSlash, FaEye } from "react-icons/fa";
import ConfirmDelete from "../ConfirmDelete/ConfirmDelete";
import api from "../../api/api";
import "./BibliotekarCard.css";


function BibliotekarCard({ bibliotekar, ulogovaniBibliotekar, onRefresh }) {
  const [error, setError] = useState("");
  const [showConfirm, setShowConfirm] = useState(false);
  const [isEditing, setIsEditing] = useState(false);

  const isMyProfile = Number(ulogovaniBibliotekar?.jbr) === Number(bibliotekar.jbr);

  const [imePrezime, setImePrezime] = useState(bibliotekar.imePrezime);
  const [jmbg, setJMBG] = useState(bibliotekar.jmbg);
  const [grad, setGrad] = useState(bibliotekar.grad);
  const [adresa, setAdresa] = useState(bibliotekar.adresa);
  const [telefon, setTelefon] = useState(bibliotekar.telefon);
  const [email, setEmail] = useState(bibliotekar.email);
  const [plata, setPlata] = useState(bibliotekar.plata);
  const [trenutnoZaposljen, setTrenutnoZaposljen] = useState(bibliotekar.trenutnoZaposljen);
  const [lozinka, setLozinka] = useState("");
  const [datumRodjenja, setDatumRodjenja] = useState(bibliotekar.datumRodjenja);
  const [datumZaposljenja, setDatumZaposljenja] = useState(bibliotekar.datumZaposljenja);
  const [pol, setPol] = useState(bibliotekar.pol);
  const [showPassword, setShowPassword] = useState(false);
  const [realPassword, setRealPassword] = useState("");



  const formatDate = (dateString) => {
    if (!dateString) return "";
    const d = new Date(dateString);
    const day = String(d.getDate()).padStart(2, "0");      
    const month = String(d.getMonth() + 1).padStart(2, "0"); 
    const year = d.getFullYear();                            
    return `${day}.${month}.${year}.`;
  };

  const togglePassword = async () => {
    if (!showPassword) {
      try {
        const res = await api.get(`/Bibliotekar/PreuzmiLozinku/${bibliotekar.jbr}`);
        setRealPassword(res.data.lozinka);
        
        if (isEditing && isMyProfile) {
          setLozinka(res.data.lozinka); 
        }

      } catch (err) {
        console.error("Lozinka nije preuzeta", err);
      }
    }
    setShowPassword(prev => !prev);
  };

  const startEditing = async () => {
    setIsEditing(true);
    setError("");

    if (isMyProfile) {
      try {
        if (!realPassword) {
          const res = await api.get(`/Bibliotekar/PreuzmiLozinku/${bibliotekar.jbr}`);
          setRealPassword(res.data.lozinka);
          setLozinka(res.data.lozinka); 
        } else {
          setLozinka(realPassword);
        }
      } catch (err) {
        console.error("Lozinka nije preuzeta", err);
      }
    }
  };


  const cancelEditing = () => {
    setIsEditing(false);
    setError("");

    setImePrezime(bibliotekar.imePrezime);
    setJMBG(bibliotekar.jmbg);
    setGrad(bibliotekar.grad);
    setDatumRodjenja(bibliotekar.datumRodjenja);
    setAdresa(bibliotekar.adresa);
    setTelefon(bibliotekar.telefon);
    setEmail(bibliotekar.email);
    setPlata(bibliotekar.plata);
    setDatumZaposljenja(bibliotekar.datumZaposljenja);
    setTrenutnoZaposljen(bibliotekar.trenutnoZaposljen);
    setLozinka("");
  };

  const deleteBibliotekar = async () => {
    try {
      await api.delete(
        `/Bibliotekar/ObrisiBibliotekara/${bibliotekar.jbr}`
      );
      setError("");
      setShowConfirm(false);
      if (onRefresh) onRefresh();
    } catch (err) {
      setShowConfirm(false);
      if (err.response && err.response.data) {
        setError(err.response.data);
      } else {
        setError("Greška pri brisanju bibliotekara");
      }
    }
  };

  const confirmAndDelete = () => {
    setError("");
    setShowConfirm(true);
  };

  const saveChanges = async () => {
  try {
    const dto = {
      ImePrezime: imePrezime,
      JMBG: jmbg,
      DatumRodjenja: datumRodjenja
        ? new Date(datumRodjenja).toISOString()
        : null,
      Pol: pol,
      Grad: grad,
      Adresa: adresa,
      DatumZaposljenja: datumZaposljenja
        ? new Date(datumZaposljenja).toISOString()
        : null,
      TrenutnoZaposljen: trenutnoZaposljen,
      Telefon: telefon,
      Email: email
    };

    if (lozinka && lozinka.length >= 3) {
      dto.Lozinka = lozinka;
    }

    if (plata !== "" && Number(plata) > 0) {
      dto.Plata = Number(plata);
    }

    await api.put(
      `/Bibliotekar/PromeniBibliotekara/${bibliotekar.jbr}`,
      dto
    );

    setIsEditing(false);
    setError("");
    setLozinka("");
    setShowPassword(false);

    if (onRefresh) onRefresh();
  } catch (err) {
    const data = err.response?.data;

    if (typeof data === "string") {
      setError(data);
    } else if (data?.title) {
      setError(data.title);
    } else {
      setError("Greška sa servera");
    }
  }

};

  useEffect(() => {
    const fetchPassword = async () => {
      if (isMyProfile) {
        try {
          const res = await api.get(`/Bibliotekar/PreuzmiLozinku/${bibliotekar.jbr}`);
          setLozinka(res.data.lozinka); 
        } catch (err) {
          console.error("Lozinka nije preuzeta", err);
        }
      }
    };

    fetchPassword();
  }, [bibliotekar.jbr, isMyProfile]);



  return (
    <div className="bibliotekarcard-container">
      <div className="bibliotekarcard-header">
        <div className="bibliotekarcard-name">
          <input
            data-testid={`bibliotekar-card-ime-${bibliotekar.jbr}`}
            className={`bibliotekarcard-title ${isEditing ? "editing" : ""}`}
            type="text"
            value={imePrezime}
            readOnly={!isEditing}
            onChange={(e) => setImePrezime(e.target.value)}
            spellCheck={false}
          />
        </div>


        <div className="bibliotekarcard-actions">
          {!isEditing && (
            <>
              <button
                data-testid={`bibliotekar-edit-${bibliotekar.jbr}`}
                className="bibliotekarcard-btn edit"
                title="Izmeni"
                onClick={startEditing}
              >
                <FaEdit />
              </button>

              <button
                data-testid={`bibliotekar-delete-${bibliotekar.jbr}`}
                className="bibliotekarcard-btn delete"
                onClick={confirmAndDelete}
                title="Obriši"
              >
                <FaTrash />
              </button>
            </>
          )}

          {isEditing && (
            <>
              <button
                data-testid={`bibliotekar-save-${bibliotekar.jbr}`}
                className="bibliotekarcard-btn save"
                title="Sačuvaj"
                onClick={saveChanges}
              >
                <FaCheck />
              </button>

              <button
                className="bibliotekarcard-btn cancel"
                title="Otkaži"
                onClick={cancelEditing}
              >
                <FaTimes />
              </button>
            </>
          )}
        </div>

      </div>

      <div className="bibliotekarcard-details">
        <div className="field">
          <label>JBR:</label>
          <input 
            type="text" 
            value={bibliotekar.jbr} 
            readOnly 
          />
        </div>
        
        <div className="field">
          <label>JMBG:</label>
          <input
            type="text"
            value={jmbg}
            readOnly = {!isEditing}
            onChange={(e) => setJMBG(e.target.value)}
            spellCheck={false}
          />
        </div>

        <div className="field">
          <label>Datum rođenja:</label>

          {!isEditing && (
            <span className="readonly-text">
              {formatDate(datumRodjenja)}
            </span>
          )}

          {isEditing && (
              <input
                type="date"
                value={datumRodjenja?.slice(0, 10)}
                onChange={(e) => setDatumRodjenja(e.target.value)}
              />
          )}
        </div>


        <div className="field">
          <label>Pol:</label>

          {!isEditing && (
            <span className="readonly-text">{bibliotekar.pol}</span>
          )}

          {isEditing && (
            <div className="radio-group">
              <label>
                <input
                  type="radio"
                  value="Ž"
                  checked={pol === "Ž"}
                  onChange={(e) => setPol(e.target.value)}
                />
                Ž
              </label>

              <label>
                <input
                  type="radio"
                  value="M"
                  checked={pol === "M"}
                  onChange={(e) => setPol(e.target.value)}
                />
                M
              </label>
            </div>
          )}
        </div>


        <div className="field">
          <label>Grad:</label>
          <input 
            type="text" 
            value={grad} 
            readOnly = {!isEditing}
            onChange={(e) => setGrad(e.target.value)}
            spellCheck={false}
          />
        </div>

        <div className="field">
          <label>Adresa:</label>
          <input 
            type="text" 
            value={adresa} 
            readOnly = {!isEditing}
            onChange={(e) => setAdresa(e.target.value)}
            spellCheck={false}
          />
        </div>

        <div className="field">
          <label>Datum zapošljenja:</label>

          {!isEditing && (
            <span className="readonly-text">
              {formatDate(datumZaposljenja)}
            </span>
          )}

          {isEditing && (
            <input
              type="date"
              value={datumZaposljenja?.slice(0, 10)}
              onChange={(e) => setDatumZaposljenja(e.target.value)}
            />
          )}
        </div>


        <div className="field">
          <label>Trenutno zapošljen:</label>

          {!isEditing && (
            <span className="readonly-text">
              {bibliotekar.trenutnoZaposljen}
            </span>
          )}

          {isEditing && (
            <div className="radio-group">
              <label>
                <input
                  type="radio"
                  value="Da"
                  checked={trenutnoZaposljen === "Da"}
                  onChange={(e) => setTrenutnoZaposljen(e.target.value)}
                />
                Da
              </label>

              <label>
                <input
                  type="radio"
                  value="Ne"
                  checked={trenutnoZaposljen === "Ne"}
                  onChange={(e) => setTrenutnoZaposljen(e.target.value)}
                />
                Ne
              </label>
            </div>
          )}
        </div>


        <div className="field">
          <label>Plata:</label>
          <input 
            type="text" 
            value={plata} 
            readOnly = {!isEditing}
            onChange={(e) => setPlata(e.target.value)}
            onWheel={e => e.target.blur()}
            spellCheck={false}
          />
        </div>

        <div className="field">
          <label>Telefon:</label>
          <input 
            type="text" 
            value={telefon} 
            readOnly = {!isEditing}
            onChange={(e) => setTelefon(e.target.value)}
            spellCheck={false}
          />
        </div>

        <div className="field">
          <label>Email:</label>
          <input 
            type="text" 
            value={email} 
            readOnly = {!isEditing}
            onChange={(e) => setEmail(e.target.value)}
            spellCheck={false}
          />
        </div>

      <div className="field">
        <label>Lozinka:</label>

        <div className="password-field">
          {!isEditing || !isMyProfile ? (
            <>
              <span className="readonly-text">
                {showPassword ? realPassword : "•••••••"}
              </span>
              <button
                onClick={togglePassword}
                type="button"
                className="password-toggle-btn"
              >
                {showPassword ? <FaEyeSlash /> : <FaEye />}
              </button>
            </>
          ) : (
            <>
              <input
                type="text"
                value={lozinka}
                onChange={(e) => setLozinka(e.target.value)}
                spellCheck={false}
              />
              <button
                onClick={togglePassword}
                type="button"
                className="password-toggle-btn"
              >
                {showPassword ? <FaEyeSlash /> : <FaEye />}
              </button>
            </>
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
          message={`Da li ste sigurni da želite da obrišete bibliotekara "${bibliotekar.imePrezime}"?`}
          onConfirm={deleteBibliotekar}
          onCancel={() => setShowConfirm(false)}
        />
      )}
    
    </div>
    </div>
  );
}

export default BibliotekarCard;
